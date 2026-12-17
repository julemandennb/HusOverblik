using System.ComponentModel.DataAnnotations;

namespace HusOverblik.Model
{
    public class Household: BaseEntity
    {
        [Required]
        [StringLength(150)]
        public  string? Name { get; set; }

        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        public ICollection<HouseholdMember> Members { get; set; } = new List<HouseholdMember>();

        public ICollection<Zoner> Zoners { get; set; } = new List<Zoner>();

    }
}
