using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using AlterForm.Shared.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AlterForm;

public sealed class AlterSetting
{
    public int id { get; set; }
    [Required] [Range(0,7)] public ConfigKey key { get; set; } 
    [Required] public string? value {get; set; }
    public DateTimeOffset updated_at { get; private set; } = DateTimeOffset.UtcNow;
    [Required] public Guid? updated_by { get; set; }
    
}

public sealed class AlterDefaults
{
    public const long size_limit = 20 * 1024 * 1024;
    public const long pixel_limit = 100_000_000;
    public const int tag_limit = 20;
    public const int post_rate_limit = 20; //per hour
    public const int comment_rate_limit = 20; //per hour
    public const int message_rate_limit = 50; // per 10 min
    public const int comment_limit = 500;
    public const string Theme = "material-dark";
}

public sealed class AlterConfig
{
    private readonly IDbContextFactory<AlterDB> db;
    private Dictionary<ConfigKey, string> cache = new();

    public AlterConfig(IDbContextFactory<AlterDB> _db) => db = _db;

    public async Task init_config()
    {
        var what = Enum.GetValuesAsUnderlyingType<ConfigKey>();
        using var context = await db.CreateDbContextAsync();
        var current_settings = await context.settings.ToListAsync();
        foreach(var af_default in typeof(AlterDefaults).GetProperties())
        {
        }

        foreach(var config_key in Enum.GetNames<ConfigKey>())
        {
            var af_default = typeof(AlterDefaults).GetProperty(config_key);
        }
    }

}
