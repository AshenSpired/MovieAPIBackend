using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models.Episodes;
using MyWebApplication.Models.Mapper;
using MyWebApplication.Models.Movies;
using MyWebApplication.Models.Requests;
using MyWebApplication.Models.Requests.Movies;
using MyWebApplication.Models.Requests.Series;
using MyWebApplication.Services.Movies;

namespace MyWebApplication.Controllers.MovieController;
[Route("[controller]/")]
public class MovieController: ControllerBase
{
    private MovieService _movieService { get; set; }

    public MovieController(MovieService movieService)
    {
        _movieService = movieService;
    }

    [HttpPost("GetMovie")]
    public async Task<MovieModel> GetMovie(GetMovieRequest request)
    {
        var movie = await _movieService.GetMovie(request.id);
        return movie;
    }

    [HttpPost("GetSeries")]
    public async Task<SeriesModel> GetSeries(GetSeriesRequest request)
    {
        var series = await _movieService.GetSeries(request.Id);
        return series;
    }

    [HttpPost("GetSeason")]
    public async Task<SeasonModel> GetSeason(GetSeasonRequest request)
    {
        var season = await _movieService.GetSeason(request.Id);
        return season;
    }

    [HttpPost("GetEpisode")]
    public async Task<EpisodeModel> GetEpisode(GetEpisodeRequest request)
    {
        var episode = await _movieService.GetEpisode(request.Id);
        return episode;
    }

    [HttpPost("GetMoviesByCategory")]
    public async Task<List<MediaModel>> GetMoviesByCategory([FromBody]GetMoviesByCategoryRequest request)
    {
        return await _movieService.GetMoviesByCategory(request);
    }

    [HttpPost("GetAllMovies")]
    public async Task<List<MovieCategoryViewModel>> GetAllMovies()
    {
        return await _movieService.GetAllMovies();
    }

    [HttpPost("SearchAllMovies")]
    public async Task<List<MovieCategoryViewModel>> SearchAllMovies(GetAllMoviesRequest request)
    {
        return await _movieService.SearchAllMovies(request);
    }

    [HttpPost("AddMovie")]
    public async Task<MediaModel> AddMovie(AddMovieRequest request)
    {
        return await _movieService.AddMovie(request);
    }
}