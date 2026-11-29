using System.ComponentModel.DataAnnotations;

public class Comment
{
    public Comment() {}
    public Comment(string raw_body, Guid author, Guid content, Guid? reply_to)
    {
        body = !string.IsNullOrWhiteSpace(raw_body) && raw_body.Length > 500 ? raw_body.Trim() : throw new ArgumentException("Comment too long");
        author_id = author;
        content_id = content;
    }

    [Key] public Guid id {get;set;}
    public Guid content_id {get;set;}
    public Guid author_id {get;set;}
    public Guid reply_to {get;set;}
    [Required] [StringLength(500, MinimumLength = 2)] public string? body {get;set;}
    public bool hidden {get;set;} = false;
    public Guid? hidden_by {get;set;}
    public DateTimeOffset? hidden_at {get;set;}
    public DateTimeOffset created_at {get;set;} = DateTimeOffset.UtcNow;
}