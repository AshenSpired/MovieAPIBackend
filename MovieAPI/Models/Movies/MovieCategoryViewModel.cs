namespace MyWebApplication.Models.Movies;

public class MovieCategoryViewModel
{
   public uint Id { get; set; }
   
   public string Name { get; set; }
   
   public List<MovieModel> Movies { get; set; }
}