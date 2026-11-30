using System.ComponentModel.DataAnnotations;

public class Comment
{
    public Comment() {}
    public Comment(string raw_body, Guid author, Guid content, Guid? reply)
    {
        body = !string.IsNullOrWhiteSpace(raw_body) && raw_body.Length > 500 ? raw_body.Trim() : throw new ArgumentException("Comment too long");
        author_id = author;
        content_id = content;
        if(reply != null) reply_to = reply;
    }

    [Key] public Guid id {get;set;}
    public Guid content_id {get;set;}
    public Guid author_id {get;set;}
    public Guid? reply_to {get;set;}
    [Required] [StringLength(500, MinimumLength = 2)] public string? body {get;set;}
    public bool hidden {get;set;} = false;
    public Guid? hidden_by {get;set;}
    public DateTimeOffset? hidden_at {get;set;}
    public DateTimeOffset created_at {get;set;} = DateTimeOffset.UtcNow;
}

public class Like
{
    public Like() {}
    public Like(Guid content, Guid liker)
    {
        content_id = content;
        liked_by = liker;
    }
    [Key] public Guid id {get;set;}
    public Guid content_id {get;set;}
    public Guid liked_by {get;set;} 
    public DateTimeOffset liked_at {get;set;} = DateTimeOffset.UtcNow;
}

public class Report
{
    public Report() {}

    public Report(string report_title, string report_details)
    {
        title = report_title;
        details = report_details;
    }

    [Key] public Guid id {get;set;}
    public Guid content_id {get;set;}
    public Guid reported_by {get;set;}
    public DateTimeOffset reported_at {get;set;} = DateTimeOffset.UtcNow;
    public string? title {get;set;}
    public string? details {get;set;}
}