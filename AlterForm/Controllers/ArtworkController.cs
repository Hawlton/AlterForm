using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using AlterForm.ServerUtils;
using AlterForm.Shared;
using AlterForm.Shared.AntiPatterns;
using AlterForm.Shared.Domain;
using AlterForm.Shared.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlterForm;

[ApiController]
[Route("api/[controller]")]
public class ArtworkController : Controller
{
    private readonly IDbContextFactory<AlterDB> context;
    private readonly AlterConfig config;
    private readonly UserManager<AlterUser> user_mgr;

    public ArtworkController(IDbContextFactory<AlterDB> _context, AlterConfig _config, UserManager<AlterUser> _user_mgr) => (context, config, user_mgr) = (_context, _config, _user_mgr);

    [IgnoreAntiforgeryToken]
    [HttpGet("blob/{id:guid}")]
    public async Task<IActionResult> blob([FromRoute] Guid id)
    {
        Console.WriteLine($"Recieved GUID: {id.ToString()}");
        var db = await context.CreateDbContextAsync();
        var art = await db.artwork.Where(a => a.id == id).FirstOrDefaultAsync();
        if(art?.file_path == null) return NotFound();
        string? user_id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await user_mgr.FindByIdAsync(user_id ?? String.Empty);
        switch (art.visibility)
        {
            case ContentVisibility.Public:
                return File(await System.IO.File.ReadAllBytesAsync(art.file_path), art.content_type);
            case ContentVisibility.Private:
                if(User.Identity == null || !User.Identity.IsAuthenticated) return Forbid();
                if(user == null || user.Id != art.author_id) return Forbid();
                return File(await System.IO.File.ReadAllBytesAsync(art.file_path), art.content_type);
            case ContentVisibility.FollowersOnly:
                var author = await user_mgr.FindByIdAsync(art.author_id.ToString()) ?? throw new InvalidOperationException("Author cannot be null");
                if(user == null || !author.followed_users.Contains(user.Id)) return Forbid();
                return File(await System.IO.File.ReadAllBytesAsync(art.file_path), art.content_type);
        }
        return BadRequest();

    }

    [Authorize]
    [HttpPost("upload")]
    public async Task<IActionResult> upload([FromForm] ContentDTO metadata, IFormFile artwork, IFormFile? thumbnail)
    {
        Console.WriteLine($"Upload Recieved");
        bool file_written = false;
        Guid user_id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Could not parse user id guid"));
        var user = await user_mgr.FindByIdAsync(user_id.ToString());
        if(user == null || user.mod_state == UserModeration.LoginDisabled) 
        {
            Console.WriteLine("problem with user state");
            return BadRequest("User not found or banned");
        }
        Console.WriteLine("User validated");
        if(user.mod_state == UserModeration.UploadDisabled || user.mod_state == UserModeration.ReadOnly) return BadRequest($"Upload Restricted: {user.mod_state_reason}");
        string filename = $"{user.UserName}_{Guid.CreateVersion7()}.png";
        string filepath = Path.Combine(Globals.af_content, filename);
        try
        {
            Console.WriteLine("Resolving tags");
            var resolve_context = await context.CreateDbContextAsync();
            var tag_resolver = new TagResolver(resolve_context);
            List<ContentTag> resolved_tags = await tag_resolver.resolve_async(metadata.tag_list, user, config.current_config.tag_limit);

            Console.WriteLine("Encoding and saving image");
            using var img_stream = new MemoryStream(); // image
            await artwork.CopyToAsync(img_stream);
            img_stream.Position = 0;
            var alter_img = await AlterEncode.alter_stream(img_stream);
            await System.IO.File.WriteAllBytesAsync(filepath, alter_img);
            file_written = true;

            Console.WriteLine("Encodinga and saving thumbnail");
            using var thumb_stream = new MemoryStream(); // thumbnail
            if(thumbnail == null) await artwork.CopyToAsync(thumb_stream);
            else await thumbnail.CopyToAsync(thumb_stream);

            Console.WriteLine("Saving metatdata to database");
            var meta = new ContentMeta(thumb_stream, resolved_tags, user_id, filepath); // metadata
            var new_art = await Artwork.CreateAsync(metadata, meta);
            var art_context = await context.CreateDbContextAsync();
            art_context.artwork.Add(new_art);
            await art_context.SaveChangesAsync();

        }catch(Exception ex)
        {
            if(file_written) System.IO.File.Delete(filepath);
            Console.WriteLine($"Malformed request received. Error: {ex.Message} from user: {user.UserName}");
            if(config.alter_debug == true) return BadRequest(ex.Message);
            else return BadRequest();
        }
        return Ok();
    }


}