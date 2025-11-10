using Microsoft.EntityFrameworkCore;
using MyWebApplication.Models;
using MyWebApplication.Models.Categories;

namespace MyWebApplication.Repositories.Navigation;

public class NavigationRepository
{
    private ApplicationDbContext _dbContext;

    public NavigationRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<MainCategoryModel>> GetMainCategories()
    {
        return await _dbContext.MainCategories.ToListAsync();
    }

    public async Task<List<MediaCategoryModel>> GetMediaCategories()
    {
        return await _dbContext.MediaCategories.ToListAsync();
    }
}