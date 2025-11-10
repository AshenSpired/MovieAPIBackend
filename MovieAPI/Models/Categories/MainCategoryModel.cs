using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebApplication.Models.Categories;

[Table("main_categories")]
public class MainCategoryModel
{
    public uint Id { get; set; }
    public string Name { get; set; }
}