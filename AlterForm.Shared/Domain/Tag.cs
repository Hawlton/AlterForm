using System.ComponentModel.DataAnnotations;
using AlterForm.Shared.Domain.Enums;
using Microsoft.Extensions.Diagnostics.Tracing;

namespace AlterForm.Shared.Domain;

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

public sealed class ContentTag
{
    public Guid ContentItemId { get; set; }
    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
    public TagSource Source { get; set; } = TagSource.Author;
    public Guid? AddedByUserId { get; set; }
    public DateTimeOffset AddedAt { get; private set; } = DateTimeOffset.UtcNow;
}

public sealed class TagImplication
{
    [Key] public int id {get;set;}
    public int parent_id {get;set;}
    public int child_id {get;set;}
    public DateTimeOffset created_at {get; private set;} = DateTimeOffset.UtcNow;
}

