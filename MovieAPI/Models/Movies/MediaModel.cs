using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyWebApplication.Models.Categories;

namespace MyWebApplication.Models.Movies;

[Table("media")]
public class MediaModel: BaseMediaModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong Id { get; set; }
}
