using System.ComponentModel.DataAnnotations.Schema;
using MyWebApplication.Models.Movies;

namespace MyWebApplication.Models.Characteristics;

[Table("movie_characteristics")]
public class MovieCharacteristicModel
{
    public uint Id { get; set; }
    public ulong MediaId { get; set; }
    [ForeignKey(nameof(MediaId))]
    public MediaModel Media { get; set; }
    public uint CharacteristicTypeId { get; set; }
    [ForeignKey(nameof(CharacteristicTypeId))]
    public CharacteristicTypeModel Characteristic { get; set; }
    public string Value { get; set; }
}