using AlterForm.Shared.Domain.Enums;

namespace AlterForm.Shared.Domain;

public sealed class Tag
{
    public int id {get; private set;}
    public string name {get;set;} = String.Empty;
    public string display_name {get;set;} = String.Empty;
    public TagKind kind {get;set;} = TagKind.General;
    public string? description {get;set;}
    public int use_count {get;set;}
    public bool is_locked {get;set;} = false;
    public int? canonical_id {get;set;}
    public Tag? canonincal {get;set;}
    public ICollection<Tag> aliases {get;set;} = new List<Tag>();
    public ICollection<TagImplication> implies {get;} = new List<TagImplication>();
    public ICollection<TagImplication> implied_by {get;} = new List<TagImplication>();
    public DateTimeOffset created_at {get; private set;} = DateTimeOffset.UtcNow;
    public bool is_alias => canonical_id != null;


}

public sealed class ContentTag
{
    public Guid content_id { get; set; }
    public Content content {get;set;} = null!;
    public int tag_id{ get; set; }
    public Tag tag { get; set; } = null!;
    public TagSource source { get; set; } = TagSource.Author;
    public Guid? AddedByUserId { get; set; }
    public DateTimeOffset AddedAt { get; private set; } = DateTimeOffset.UtcNow;
}

public sealed class TagImplication
{
    public int antecedent_id { get; set; }          // "wolf"
    public Tag antecedent { get; set; } = null!;
    public int consequent_id { get; set; }          // "canine"
    public Tag consequent { get; set; } = null!;
    public DateTimeOffset created_at { get; private set; } = DateTimeOffset.UtcNow;
}

