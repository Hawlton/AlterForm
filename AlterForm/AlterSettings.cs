using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AlterForm;

public sealed class AlterSetting
{
    [Key] public int id { get; set; }
    [Required] public long size_limit {get;set;} = 20 * 1024 * 1024;
    [Required] public long pixel_limit {get;set;} = 100_000_000;
    [Required] [Range(0, 500)] public int tag_limit {get;set;} = 20;
    [Required] [Range(0, 500)] public int post_rate_limit {get;set;} = 20; //per hour
    [Required] [Range(0, 500)] public int comment_rate_limit {get;set;} = 20; //per hour
    [Required] [Range(0,500)] public int message_rate_limit {get;set;} = 50; // per 10 min
    [Required] [Range(0,5000)] public int comment_limit {get;set;} = 500;
    [Required] [MaxLength(30)] public string Theme {get;set;} = "material-dark";
    public DateTimeOffset updated_at { get; private set; } = DateTimeOffset.UtcNow;
    [Required] public string updated_by { get; set; } = "AF_SYSTEM";
    [Required] [MaxLength(1000)] public string update_reason {get;set;} = "Initialize Alter Form Settings";
}

public sealed class AlterConfig
{
    private readonly IDbContextFactory<AlterDB> db;
    public AlterSetting current_config = new();
    public AlterConfig(IDbContextFactory<AlterDB> _db) => db = _db;
    public async Task init_config()
    {
        Console.WriteLine("[//AlterForm//] Getting AF Site Settings...");
        using var context = await db.CreateDbContextAsync();
        var existing = await context.settings.OrderByDescending(e => e.updated_at).LastOrDefaultAsync();
        if(existing != null)
        {
            Console.WriteLine($"[//AlterForm//] Config Found. Last Updated by: {existing.updated_by} at {existing.updated_at}");
            current_config = existing;
            return;
        }
        Console.WriteLine("[//AlterForm//] AF Site Settings cache empty. Populating.");
        context.settings.Add(current_config);
        await context.SaveChangesAsync();
        Console.WriteLine("[//AlterForm//] Site defaults saved. Update site settings from admin panel.");
    }

    public async Task update_config(AlterSetting new_config)
    {
        using var context = await db.CreateDbContextAsync();
        context.settings.Add(new_config);
        await context.SaveChangesAsync();
        Console.WriteLine($"[//AlterForm//] {new_config.updated_by} has updated AF Site Settings");
        Console.WriteLine($"[//AlterForm//] Current Time: {new_config.updated_at.ToString("G")}");
        Console.WriteLine($"[//AlterForm//] Reason: {new_config.update_reason}");
    }

}
