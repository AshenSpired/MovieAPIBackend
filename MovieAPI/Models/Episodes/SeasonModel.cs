using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using MyWebApplication.Models.Mapper;

namespace MyWebApplication.Models.Episodes;

[Table("seasons")]
public class SeasonModel
{
    public uint Id { get; set; }
    
    public uint SeriesId { get; set; }
    [ForeignKey(nameof(SeriesId))]
    [JsonIgnore]
    public SeriesModel Series { get; set; }
    [NotMapped]
    public List<EpisodeModel> Episodes { get; set; }
    [NotMapped]
    public int EpisodeCount { get; set; }
}