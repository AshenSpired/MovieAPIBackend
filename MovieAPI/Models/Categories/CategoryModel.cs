using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebApplication.Models.Categories;

[Table("categories")]
public class CategoryModel
{
    public uint Id { get; set; }
    public string Name { get; set; }
}