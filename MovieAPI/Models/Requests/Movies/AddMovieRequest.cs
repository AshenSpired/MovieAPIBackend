using System.Text.Json.Serialization;

namespace MyWebApplication.Models.Requests.Movies;

public class AddMovieRequest
{
    public string Name { get; set; }
    public uint NavigationCategoryId { get; set; }
    public IFormFile VideoPreview { get; set; }
    public IFormFile ImagePreview { get; set; }
    [JsonIgnore]
    public string VideoFilePath { get; set; }
    [JsonIgnore]
    public string ImageFilePath { get; set; }
    public string Description { get; set; }
}