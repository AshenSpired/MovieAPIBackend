namespace MyWebApplication.Models.Requests.Movies;

public class GetMoviesByCategoryRequest
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public uint CategoryId { get; set; }
}