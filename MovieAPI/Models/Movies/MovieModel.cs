using MyWebApplication.Models.Categories;

namespace MyWebApplication.Models.Movies;

public class MovieModel
{
    public ulong Id { get; set; }
    public string Name { get; set; }
    public MediaModel Media { get; set; }
    public MediaCategoryModel Category { get; set; }
}