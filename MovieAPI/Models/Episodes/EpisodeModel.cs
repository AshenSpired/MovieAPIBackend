using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using MyWebApplication.Models.Episodes;
using MyWebApplication.Models.Movies;

namespace MyWebApplication.Models.Mapper;

[Table("episodes")]
public class EpisodeModel
{
    public uint Id { get; set; }
    public uint SeasonId { get; set; }
    
    [ForeignKey(nameof(SeasonId))]
    [JsonIgnore]
    public SeasonModel Season { get; set; }
    
    public ulong MediaId { get; set; }
    [ForeignKey(nameof(MediaId))]
    public MediaModel Media { get; set; }
    
}