using System.ComponentModel.DataAnnotations;

public class Comment
{
    [Key] public Guid id {get;set;}
    public Guid content_id {get;set;}
    public Guid author_id {get;set;}
    public string body {get;set;}
    public DateTimeOffset created_at {get;set;} = DateTimeOffset.UtcNow;
}