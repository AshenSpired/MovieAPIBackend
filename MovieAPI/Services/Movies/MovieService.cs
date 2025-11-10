using MyWebApplication.Models.Episodes;
using MyWebApplication.Models.Mapper;
using MyWebApplication.Models.Movies;
using MyWebApplication.Models.Requests.Movies;
using MyWebApplication.Repositories.Movie;

namespace MyWebApplication.Services.Movies;

public class MovieService
{
    private const string directoryPath = $@"C:\Users\kwata\WebstormProjects\movieapp\src\assets\";
    private const string serverPath = $@"http://127.0.0.1:8080/src/assets/";
    private MovieRepository _movieRepository { get; set; }

    public MovieService(MovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }
    
    public async Task<MovieModel> GetMovie(uint id)
    {
        return await _movieRepository.GetMovie(id);
    }

    public async Task<SeriesModel> GetSeries(uint id)
    {
        return await _movieRepository.GetSeries(id);
    }

    public async Task<SeasonModel> GetSeason(uint id)
    {
        return await _movieRepository.GetSeason(id);
    }
    
    public async Task<EpisodeModel> GetEpisode(uint id)
    {
        return await _movieRepository.GetEpisode(id);
    }

    public async Task<List<MovieCategoryViewModel>> SearchAllMovies(GetAllMoviesRequest request)
    {
        if (request.query == null)
        {
            return new List<MovieCategoryViewModel>();
        }
        var query = request.query.ToLower();
        return await _movieRepository.SearchAllMovies(query);
    }

    public async Task<List<MovieCategoryViewModel>> GetAllMovies()
    {
        
        return await _movieRepository.GetAllMovies();
    }

    public async Task<MediaModel> AddMovie(AddMovieRequest request)
    {
        var movie = await SavePreviews(request);
        
        return await _movieRepository.AddMovie(movie);
    }

    public async Task<List<MediaModel>> GetMoviesByCategory(GetMoviesByCategoryRequest request)
    {
        return await _movieRepository.GetMoviesByCategory(request);
    }

    public async Task<AddMovieRequest> SavePreviews(AddMovieRequest request)
    {
        string directoryPath = Path.Combine(MovieService.directoryPath, request.Name);
        

        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }
        else return null;
        
        string serverPath = Path.Combine(MovieService.serverPath, request.Name);
        
        string videoFileName = Guid.NewGuid().ToString() + ".mp4";
        string imageFileName = Guid.NewGuid().ToString() + ".jpg";

        string videoFilePath = Path.Combine(directoryPath, videoFileName);
        try
        {
            using (FileStream videoFileStream = new FileStream(videoFilePath, FileMode.Create))
            {
                await request.VideoPreview.CopyToAsync(videoFileStream);
            }
            request.VideoFilePath = Path.Combine(serverPath, videoFileName);
            
            string imageFilePath = Path.Combine(directoryPath, imageFileName);
            using (FileStream imageFileStream = new FileStream(imageFilePath, FileMode.Create))
            {
                await request.ImagePreview.CopyToAsync(imageFileStream);
            }
            request.ImageFilePath = Path.Combine(serverPath, imageFileName);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }

        return request;
    }
}