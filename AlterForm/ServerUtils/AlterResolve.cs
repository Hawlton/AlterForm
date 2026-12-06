using AlterForm.Shared.AntiPatterns;
using AlterForm.Shared.Domain;
using AlterForm.Shared.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AlterForm.ServerUtils;
public class AlterResolve
{
    public List<string> clean_tags = new();
    public AlterDB db;
    public AlterUser user;
    public AlterResolve(IEnumerable<string> raw_tags, AlterDB _db, AlterUser _user)
    {
        db = _db;
        user = _user;
        foreach(var tag in raw_tags)
        {
            var normie = AlterNormal.normie_tag(tag);
            if(string.IsNullOrEmpty(normie) || !clean_tags.Contains(normie)) continue;
            else clean_tags.Add(normie);
        }
    }

    public async Task<List<Tag>> resolve_async()
    {
        var result = new List<Tag>();
        var found = await db.tags.Where(t => clean_tags.Contains(t.slug) && t.is_locked == false).Include(t => t.aliases).AsNoTracking().ToListAsync();
        result.AddRange(found);
        if(user.mod_state != UserModeration.TagCreationDisabled || user.mod_state != UserModeration.ReadOnly)
        {
            List<Tag> new_tags = new();
            foreach(var tag in clean_tags.Where(c => !found.Any(t => t.slug == c)))
            {
                Tag new_tag = new() {slug = tag, display_name = tag.Replace('_', ' ')};
                result.Add(new_tag);
                new_tags.Add(new_tag);
                Console.WriteLine($"Adding new tag: {new_tag.slug} | from user: {user.UserName}");
            }
            db.tags.AddRange(new_tags);
            await db.SaveChangesAsync();
        }
        return result;
    }
}