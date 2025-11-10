using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models.Categories;
using MyWebApplication.Services.Navigation;

namespace MyWebApplication.Controllers;
[Route("[controller]/")]
public class NavigationController: ControllerBase
{
    private NavigationService _navigationService;

    public NavigationController(NavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [HttpGet("GetMainCategories")]
    public async Task<List<MainCategoryModel>> GetMainCategories()
    {
        return await _navigationService.GetMainCategories();
    }

    [HttpGet("GetNavigationCategories")]
    public async Task<List<MediaCategoryModel>> GetNavigationCategories()
    {
        return await _navigationService.GetMediaCategories();
    }
}