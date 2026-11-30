using System.ComponentModel.DataAnnotations;
using AlterForm.Shared.Domain.Enums;

//Blazor EditForm and @title handle base64 encoding and anti-forgery tokens automatically when using ApiController or static form submission
public class ContentDTO
{
    [Required] [StringLength(3, MinimumLength = 50)] public string? title {get;set;}
    [Required] public string? description {get;set;}
    [Required] [Range(0,3)] public MaturityRating rating {get;set;} = MaturityRating.General;
    [Required] [Range(0,7)] public ContentKind kind {get;set;} = ContentKind.Artwork;
    [Required] [Range(0,3)] public ContentVisibility visibility {get;set;} = ContentVisibility.Public;
    [MinLength(1)] [MaxLength(30)] public List<string> tag_list {get;set;} = new();
    public bool downloadable {get;set;} = false;
}