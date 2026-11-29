using AlterForm;

public sealed class Tag
{
    public int id {get; private set;}
    public string slug {get;set;} = String.Empty;
    public string display_name {get;set;} = String.Empty;
    public TagKind kind {get;set;} = TagKind.General;
    public string? description {get;set;}
    public int use_count {get;set;}
    public bool is_locked {get;set;} = false;
    public int? canonical_id {get;set;}
    public ICollection<Tag> aliases {get;set;} = new List<Tag>();
    public ICollection<TagImplication> implies {get;} = new List<TagImplication>();
    public ICollection<TagImplication> implied_by {get;} = new List<TagImplication>();
    public DateTimeOffset created_at {get; private set;} = DateTimeOffset.UtcNow;
    public bool is_alias => canonical_id != null;
}

public sealed class TagImplication
{
    public int parent_id {get;set;}
    public int child_id {get;set;}
    public DateTimeOffset created_at {get; private set;} = DateTimeOffset.UtcNow;
}

public sealed class ContentTag
{
    public Guid content_item { get; set; }

    public int tag_id { get; set; }

    public TagSource source { get; set; } = TagSource.Author;

    public Guid? added_by { get; set; }

    public DateTimeOffset added_at { get; private set; } = DateTimeOffset.UtcNow;
}