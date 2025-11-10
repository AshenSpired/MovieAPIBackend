using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using MyWebApplication.Models.Categories;

namespace MyWebApplication.Models.Movies;


public class BaseMediaModel
{
    public string Name { get; set; }
    public uint MediaCategoryId { get; set; }
    [ForeignKey(nameof(MediaCategoryId))]
    public MediaCategoryModel Category { get; set; }
    
    public string PreviewURL { get; set; }
    
    public string PreviewImageURL { get; set; }
    
    public string Description { get; set; }
    
    public string Metadata { get; set; }
}