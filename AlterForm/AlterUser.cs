using Microsoft.AspNetCore.Identity;

namespace AlterForm;

public class AlterUser : IdentityUser<Guid>
{
    public string? display_name {get;set;} 
    public string? current_species {get;set;}
    public string bio {get;set;} = "Nothing here but us chickens";
    public byte[] avatar_bytes {get;set;} = []; // I know, I don't feel like dealing with s3 buckets rn.
    public byte[] banner_bytes {get;set;} = []; // You've done worse don't judge.
    public MaturityRating maturity_ceiling {get;set;} = MaturityRating.General;
    public List<Guid> published_content {get;set;} = new();
    public List<Guid> liked_content {get;set;} = new();
    public List<Guid> followed_users {get;set;} = new();
    public List<Guid> blocked_users {get;set;} = new();
    public List<string> moderation_notes {get;set;} = new();
    public UserModeration mod_state {get;set;} = UserModeration.Nominal;
    public string mod_state_reason {get;set;} = "The moderation team has not provided a reason for actions taken on your account";


}