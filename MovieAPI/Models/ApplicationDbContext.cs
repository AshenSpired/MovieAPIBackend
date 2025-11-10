using Microsoft.EntityFrameworkCore;
using MyWebApplication.Models.Categories;
using MyWebApplication.Models.Characteristics;
using MyWebApplication.Models.Episodes;
using MyWebApplication.Models.Mapper;
using MyWebApplication.Models.Movies;
using MyWebApplication.Models.Users;

namespace MyWebApplication.Models;

public class ApplicationDbContext: DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<UserModel> Users { get; set; }
    public DbSet<RoleModel> Roles { get; set; }
    public DbSet<MediaModel> Movies { get; set; }
    public DbSet<MainCategoryModel> MainCategories { get; set; }
    public DbSet<SeriesModel> Series { get; set; }
    
    public DbSet<SeasonModel> Seasons { get; set; }
    public DbSet<EpisodeModel> Episodes { get; set; }
    
    public DbSet<CharacteristicTypeModel> CharacteristicTypes { get; set; }
    public DbSet<MovieCharacteristicModel> MovieCharacteristics { get; set; }
    public DbSet<MediaCategoryModel> MediaCategories { get; set; }
}