using System.ComponentModel.DataAnnotations;

namespace HusOverblik.Model
{
    public class TemperatureType:BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string? Name { get; set; }

        public ICollection<Zoner> Zoners { get; set; } = new List<Zoner>();
    }
}
