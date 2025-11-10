using Microsoft.EntityFrameworkCore;
using MyWebApplication.Enums;
using MyWebApplication.Models;
using MyWebApplication.Models.Episodes;
using MyWebApplication.Models.Mapper;
using MyWebApplication.Models.Movies;
using MyWebApplication.Models.Requests.Movies;

namespace MyWebApplication.Repositories.Movie;

public class MovieRepository
{
    private ApplicationDbContext _dbContext { get; set; }

    public MovieRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MovieModel> GetMovie(uint id)
    {
        var movie = await _dbContext
            .Movies
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        return new MovieModel()
        {
            Id = movie.Id,
            Category = movie.Category,
            Media = movie,
            Name = movie.Name
        };
    }

    public async Task<SeriesModel> GetSeries(uint seriesId)
    {
        var series = await _dbContext
            .Series
            .Include(s => s.Media)
            .ThenInclude(m => m.Category)
            .FirstOrDefaultAsync(s => s.MediaId == seriesId);
        series.Seasons = new List<SeasonModel>();
        
        var seasons = await _dbContext.Seasons
            .Where(s => s.SeriesId == series.Id)
            .ToListAsync();
        series.SeasonCount = seasons.Count;

        foreach (var season in seasons)
        {
            var episodes = await _dbContext
                .Episodes
                .Include(e => e.Media)
                .ThenInclude(m => m.Category)
                .Where(e => e.SeasonId == season.Id).ToListAsync();
            season.Episodes = episodes;
            season.EpisodeCount = episodes.Count;
            series.Seasons.Add(season);
        }

        return series;
    }

    public async Task<SeasonModel> GetSeason(uint seasonId)
    {
        var season = await _dbContext.Seasons.FirstOrDefaultAsync(s => s.Id == seasonId);
        season.Episodes = await _dbContext.Episodes.Where(e => e.Id == season.Id).ToListAsync();
        return season;
    }

    public async Task<EpisodeModel> GetEpisode(uint episodeId)
    {
        return await _dbContext.Episodes.FirstOrDefaultAsync(e => e.Id == episodeId);
    }

    public async Task<List<MovieCategoryViewModel>> GetAllMovies()
    {
        List<MovieCategoryViewModel> movieCategories = new List<MovieCategoryViewModel>();
        var categories = await _dbContext.MediaCategories.ToListAsync();
        foreach (var category in categories)
        {
            List<MediaModel> movies = new List<MediaModel>();
            if (category.Id == (uint)CategoryEnum.Сериалы)
            {
                movies = await _dbContext
                    .Series
                    .Select(s => s.Media)
                    .ToListAsync();
            }
            else
            {
                movies = await _dbContext
                    .Movies
                    .OrderBy(m => m.Id)
                    .Where(m => m.MediaCategoryId == category.Id)
                    .ToListAsync();
            }
            
            var movieList = new List<MovieModel>();
            foreach (var movie in movies)
            {
                movieList.Add(new MovieModel()
                {
                    Category = movie.Category,
                    Id = movie.Id,
                    Media = movie,
                    Name = movie.Name
                });
            }
            movieCategories.Add(new MovieCategoryViewModel()
            {
                Id = category.Id,
                Movies = movieList,
                Name = category.Name
            });
        }

        return movieCategories;
    }
    
    public async Task<List<MovieCategoryViewModel>> SearchAllMovies(string query)
    {
        List<MovieCategoryViewModel> movieCategories = new List<MovieCategoryViewModel>();
        var categories = await _dbContext.MediaCategories.ToListAsync();
        foreach (var category in categories)
        {
            List<MediaModel> movies = new List<MediaModel>();
            if (category.Id == (uint)CategoryEnum.Сериалы)
            {
                movies = await _dbContext
                    .Series
                    .Select(s => s.Media)
                    .Where(m => m.Name.ToLower().Contains(query))
                    .ToListAsync();
            }
            else
            {
                movies = await _dbContext
                    .Movies
                    .OrderBy(m => m.Id)
                    .Where(m => m.MediaCategoryId == category.Id)
                    .Where(m => m.Name.ToLower().Contains(query))
                    .ToListAsync();
            }
            
            var movieList = new List<MovieModel>();
            foreach (var movie in movies)
            {
                movieList.Add(new MovieModel()
                {
                    Category = movie.Category,
                    Id = movie.Id,
                    Media = movie,
                    Name = movie.Name
                });
            }
            movieCategories.Add(new MovieCategoryViewModel()
            {
                Id = category.Id,
                Movies = movieList,
                Name = category.Name
            });
        }

        return movieCategories;
    }
    
    

    public async Task<MediaModel> AddMovie(AddMovieRequest request)
    {
        MediaModel model = new()
        {
            Name = request.Name,
            MediaCategoryId = request.NavigationCategoryId,
            PreviewURL = request.VideoFilePath,
            PreviewImageURL = request.ImageFilePath,
            Description = request.Description
        };

        await _dbContext.Movies.AddAsync(model);
        await _dbContext.SaveChangesAsync();
        return model;
    }

    public async Task<List<MediaModel>> GetMoviesByCategory(GetMoviesByCategoryRequest request)
    {
        int skipAmount = (request.PageNumber - 1) * request.PageSize;

        var movies = await _dbContext
            .Movies
            .OrderBy(m => m.Id)
            .Where(m => m.MediaCategoryId == request.CategoryId)
            .Skip(skipAmount)
            .Take(request.PageSize)
            .ToListAsync();
        return movies;
    }
    
}