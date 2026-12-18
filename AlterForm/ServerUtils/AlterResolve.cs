using AlterForm.Shared.AntiPatterns;
using AlterForm.Shared.Domain;
using AlterForm.Shared.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AlterForm.ServerUtils;
public sealed class TagResolver
{
    private readonly AlterDB db;
    public TagResolver(AlterDB db) => this.db = db;

    public async Task<List<ContentTag>> resolve_async(IEnumerable<string> raw_tags, AlterUser user, int tag_limit)
    {
        // 1. normalize, dedupe, cap
        var names = raw_tags.Select(AlterNormal.normie_tag).OfType<string>().Distinct().Take(tag_limit).ToList();

        // 2. load what exists (including locked tags, so we never try to recreate them)
        var found = await db.tags.Where(t => names.Contains(t.name)).ToListAsync();

        // 3. create the rest, if this user is allowed to
        if (user.mod_state is not (UserModeration.TagCreationDisabled or UserModeration.ReadOnly))
        {
            var known = found.Select(t => t.name).ToHashSet();
            foreach (var name in names.Where(n => !known.Contains(n)))
            {
                var tag = new Tag { name = name, display_name = name.Replace('_', ' ') };
                db.tags.Add(tag);
                found.Add(tag);
            }
            await db.SaveChangesAsync(); // assigns ids; still inside the caller's transaction
        }

        // 4. aliases -> canonical; authors can't apply locked tags
        var author_ids = found.Where(t => !t.is_locked).Select(t => t.canonical_id ?? t.id).ToHashSet();

        // 5. follow implication rules (HashSet stops cycles, depth cap stops pathological chains)
        var all_ids = new HashSet<int>(author_ids);
        var frontier = author_ids.ToList();
        for (int depth = 0; depth < 10 && frontier.Count > 0; depth++)
        {
            var current = frontier;
            frontier = await db.tag_implications.Where(i => current.Contains(i.antecedent_id)).Select(i => i.consequent_id).ToListAsync();
            frontier.RemoveAll(id => !all_ids.Add(id));
        }

        return all_ids.Select(id => new ContentTag
        {
            tag_id = id,
            source = author_ids.Contains(id) ? TagSource.Author : TagSource.Implication,
            added_by = user.Id,
        }).ToList();
    }
}