using System.ComponentModel.DataAnnotations;

public sealed class AlterSetting
{
    [Key] public int id { get; set; }
    [Required] public long size_limit {get;set;} = 20 * 1024 * 1024;
    [Required] public long pixel_limit {get;set;} = 100_000_000;
    [Required] [Range(0, 500)] public int tag_limit {get;set;} = 200;
    [Required] [Range(0, 500)] public int post_rate_limit {get;set;} = 20; //per hour
    [Required] [Range(0, 500)] public int comment_rate_limit {get;set;} = 20; //per hour
    [Required] [Range(0,500)] public int message_rate_limit {get;set;} = 50; // per 10 min
    [Required] [Range(0,5000)] public int comment_limit {get;set;} = 500;
    [Required] [MaxLength(30)] public string Theme {get;set;} = "material-dark";
    public DateTimeOffset updated_at { get; private set; } = DateTimeOffset.UtcNow;
    [Required] public string updated_by { get; set; } = "AF_SYSTEM";
    [Required] [MaxLength(1000)] public string update_reason {get;set;} = "Initialize Alter Form Settings";
}