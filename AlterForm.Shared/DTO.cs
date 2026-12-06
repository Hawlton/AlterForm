using System.ComponentModel.DataAnnotations;
using AlterForm.Shared.Domain.Enums;


//[SupplyParameterFromForm] is fucky in WASM. Works best in static server pages 
//[ApiController] is better for uploads since it still has form validation, anti-forgery, and base64 encoding built in

public class ContentDTO
{
    [Required] [StringLength(50, MinimumLength = 3)] public string? title {get;set;}
    [Required] [StringLength(5000, MinimumLength = 3)] public string? description {get;set;}
    [Required] [Range(0,3)] public MaturityRating rating {get;set;} = MaturityRating.General;
    [Required] [Range(0,7)] public ContentKind kind {get;set;} = ContentKind.Artwork;
    [Required] [Range(0,3)] public ContentVisibility visibility {get;set;} = ContentVisibility.Public;
    [MinLength(1)] [MaxLength(30)] public List<string> tag_list {get;set;} = new();
    public bool comments_enabled {get;set;} = false;
}