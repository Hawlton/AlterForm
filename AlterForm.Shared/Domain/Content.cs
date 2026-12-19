using System.ComponentModel.DataAnnotations;
using SkiaSharp;
using AlterForm.Shared.Domain.Enums;
using AlterForm.Shared.AntiPatterns;
using System.Security;

namespace AlterForm.Shared.Domain;

public class Content
{
    protected Content() {}
    protected Content(ContentDTO dto, ContentMeta meta)
    {
        // We like redundant validation around here.
        title = string.IsNullOrWhiteSpace(dto.title) ? throw new ArgumentException("Invalid title submitted") : dto.title;
        description = AlterHtml.sanitize(dto.description);
        size = meta.alter_stream.Length;
        file_path = meta.file_path;
        author_id = meta.verified_author;
        kind = Enum.IsDefined<ContentKind>(dto.kind) ? dto.kind : throw new ArgumentException("Invalid Content Kind submitted");
        rating = Enum.IsDefined<MaturityRating>(dto.rating) ? dto.rating : throw new ArgumentException("Invalid Rating submitted");
    }
    [Key] public Guid id {get;set;}
    public Guid author_id {get;set;}
    public string? title {get;set;}
    public string? description {get;set;}
    public string content_type {get;set;} = "image/png";
    public string? file_path {get;set;} 
    public long size {get;set;} = 0;
    public int like_count {get;set;} = 0;
    public ContentKind kind {get;set;}
    public MaturityRating rating {get;set;} = MaturityRating.General;
    public ContentVisibility visibility {get;set;} = ContentVisibility.Public;
    public ContentModeration mod_state {get;set;} = ContentModeration.Ok;
    public ICollection<ContentTag> tags {get;} = new List<ContentTag>();
    public bool enable_comments {get;set;} = true;
    public DateTimeOffset uploaded_at {get;set;} = DateTimeOffset.UtcNow;
    public DateTimeOffset last_edit_at {get;set;} = DateTimeOffset.UtcNow;

}

public class ContentMeta
{
    public ContentMeta(MemoryStream ms, List<ContentTag> tags, Guid author, string path)
    {
        alter_stream = ms.Length < Globals.size_limit ? ms : throw new ArgumentException("Too Big");
        resolved_tags = tags;
        verified_author = author;
        file_path = path;
    }
    public MemoryStream alter_stream {get;set;}
    public List<ContentTag> resolved_tags {get;set;}
    public Guid verified_author {get;set;}
    public string file_path {get;set;}
}

public class Artwork : Content
{
    public Artwork() {} 
    private Artwork(ContentDTO dto, ContentMeta meta) : base(dto, meta) => thumbnail = generate_thumbnail(meta.alter_stream);

    public static async Task<Artwork> CreateAsync(ContentDTO dto, ContentMeta meta) // Using this proxy constructor for async thumbnail generation
    {
        meta.alter_stream.Position = 0;
        return new Artwork(dto, meta);
    }
    
    public int res_x {get;set;}
    public int res_y {get;set;}
    public byte[]? thumbnail {get;set;}
    static readonly SKColorSpace color_space = SKColorSpace.CreateSrgb();
    byte[] generate_thumbnail(MemoryStream original)
    {
        using var codec = SKCodec.Create(original) ?? throw new ArgumentException("Could not parse image codec");
        if((long)codec.Info.Width * codec.Info.Height > Globals.pixel_limit) throw new ArgumentException("Too Big");
        if(codec.Info.Width <= 0 || codec.Info.Height <= 0) throw new ArgumentException("Invalid dimensions"); // Trust, but verify.
        res_x = codec.Info.Width;
        res_y = codec.Info.Height;
        var info = new SKImageInfo(res_x, res_y, SKColorType.Rgba8888, SKAlphaType.Premul, color_space); // this is the one artists like right?
        using var orig_bitmap = SKBitmap.Decode(codec, info);
        using var img = SKImage.FromBitmap(orig_bitmap);

        float scale = Math.Min(1f, (float)400 / Math.Max(res_x, res_y));
        int w = Math.Max(1, (int)MathF.Round(res_x * scale));
        int h = Math.Max(1, (int)MathF.Round(res_y * scale));

        var sampling = scale < 0.5f
            ? new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)
            : new SKSamplingOptions(SKCubicResampler.Mitchell);
        
        using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul, color_space));
        surface.Canvas.Clear(SKColors.Transparent);
        surface.Canvas.DrawImage(img, new SKRect(0,0,w,h), sampling);

        using var snapshot = surface.Snapshot();
        using var data = snapshot.Encode(SKEncodedImageFormat.Webp, 85);
        //using var resized_bitmap = orig_bitmap.Resize(new SKImageInfo(150,150), SKSamplingOptions.Default);
        //using var image = SKImage.FromBitmap(resized_bitmap);
        //using var data = image.Encode(SKEncodedImageFormat.Jpeg, 100);

        using var ms = new MemoryStream();
        data.SaveTo(ms);
        return ms.ToArray();
    }
}

//public class Playable : Content(ContentKind)
//{

//}
