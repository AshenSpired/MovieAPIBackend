using MyWebApplication.Models.Categories;
using MyWebApplication.Repositories.Navigation;

namespace MyWebApplication.Services.Navigation;

public class NavigationService
{
    private NavigationRepository _navigationRepository;

    public NavigationService(NavigationRepository navigationRepository)
    {
        _navigationRepository = navigationRepository;
    }

    public async Task<List<MainCategoryModel>> GetMainCategories()
    {
        return await _navigationRepository.GetMainCategories();
    }

    public async Task<List<MediaCategoryModel>> GetMediaCategories()
    {
        return await _navigationRepository.GetMediaCategories();
    }
}