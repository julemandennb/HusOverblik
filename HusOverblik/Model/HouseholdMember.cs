using HusOverblik.Data;
using HusOverblik.Shared.Enum;
using System.ComponentModel.DataAnnotations;


namespace HusOverblik.Model
{
    public class HouseholdMember:BaseEntity
    {
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

        public ApplicationUser? ApplicationUser { get; set; }

        [Required]
        public int HouseholdId { get; set; }

        public Household? Household { get; set; }

        public HouseholdRole Role { get; set; } = HouseholdRole.Member;

    }
}
