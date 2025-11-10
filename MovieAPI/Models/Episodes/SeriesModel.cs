using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using MyWebApplication.Models.Mapper;
using MyWebApplication.Models.Movies;

namespace MyWebApplication.Models.Episodes;

[Table("series")]
public class SeriesModel
{
    public uint Id { get; set; }
    public ulong MediaId { get; set; }
    
    [ForeignKey(nameof(MediaId))]
    public MediaModel Media { get; set; }
    [NotMapped]
    public List<SeasonModel> Seasons { get; set; }
    [NotMapped]
    public int SeasonCount { get; set; }
}