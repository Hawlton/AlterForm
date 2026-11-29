using System.ComponentModel.DataAnnotations;
using SkiaSharp;
using AlterForm;
using AlterForm.Shared;
using System.Xml;

public class Content
{
    public Content(ContentDTO dto)
    {
        if(dto.data.Size > Globals.size_limit) throw new InvalidOperationException($"File size limit exceeded");
        title = dto.title.Where(c => char.IsLetterOrDigit(c)).ToArray().ToString() ?? throw new InvalidOperationException($"Unnaceptable title: {dto.title}");
        description = dto.description.Where(c => char.IsLetterOrDigit(c)).ToArray().ToString() ?? throw new InvalidOperationException($"Unacceptable description: {dto.description}");
        size = dto.data.Size;
        content_type = dto.data.ContentType;
        kind = dto.kind;
        rating = dto.rating;
    }
    [Key] public Guid id {get;set;}
    public string title {get;set;}
    public string description {get;set;}
    public string content_type {get;set;} 
    public string file_path {get;set;} = Globals.af_content;
    public long size {get;set;}
    public ContentKind kind {get;set;}
    public MaturityRating rating {get;set;} 
    public ContentVisibility visibility {get;set;} = ContentVisibility.Public;
    public ContentModeration mod_state {get;set;} = ContentModeration.Ok;
    public List<Tag> tags {get;set;} = new();
    public List<Guid> liked_by {get;set;} = new();
    public bool enable_downloads {get;set;} = false;
    public bool publicly_visible {get;set;} = true;

    

}

public class Artwork : Content
{
private Artwork(ContentDTO dto, MemoryStream ms) : base(dto) => thumbnail = generate_thumbnail(ms);

public static async Task<Artwork> CreateAsync(ContentDTO dto) // Using this proxy constructor for async thumbnail generation
{
    using var ms = new MemoryStream();
    await dto.data.OpenReadStream(Globals.size_limit).CopyToAsync(ms);
    ms.Position = 0;
    return new Artwork(dto, ms);
}
    
    public int res_x {get;set;}
    public int res_y {get;set;}
    public byte[] thumbnail {get;set;}
    static readonly SKColorSpace color_space = SKColorSpace.CreateSrgb();
    byte[] generate_thumbnail(MemoryStream original)
    {
        using var codec = SKCodec.Create(original);
        if((long)codec.Info.Width * codec.Info.Height > Globals.size_limit) throw new ArgumentException("Too Big");
        res_x = codec.Info.Width;
        res_y = codec.Info.Height;
        var info = new SKImageInfo(res_x, res_y, SKColorType.Rgba8888, SKAlphaType.Premul, color_space);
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
