using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebApplication.Models.Characteristics;

[Table("characteristic_types")]
public class CharacteristicTypeModel
{
    public uint Id { get; set; }
    public string Name { get; set; }
}