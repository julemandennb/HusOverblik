using System.ComponentModel.DataAnnotations;

namespace HusOverblik.Model
{
    public class Zoner:BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string? Name { get; set; }

        [Required]
        public int TemperatureTypeId { get; set; }

        public TemperatureType? TemperatureType { get; set; }


        public int HouseholdId { get; set; }

        public virtual Household? Household { get; set; }
    }
}
