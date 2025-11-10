using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebApplication.Models.Categories;

[Table("navigation_categories")]
public class MediaCategoryModel
{
    public uint Id { get; set; }
    
    public string Name { get; set; }
}