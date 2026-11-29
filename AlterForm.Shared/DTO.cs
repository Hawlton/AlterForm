using AlterForm;
using Microsoft.AspNetCore.Components.Forms;
public class ContentDTO
{
    public ContentDTO(string _title, string _desc, List<string> _tags, IBrowserFile _data)
    {
        title = _title;
        description = _desc;
        tag_list = _tags;
        data = _data;
    }
    public string title {get;set;}
    public string description {get;set;}
    public MaturityRating rating {get;set;}
    public ContentKind kind {get;set;}
    public List<string> tag_list {get;set;} 
    public IBrowserFile data {get;set;}
}