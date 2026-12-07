using HusOverblik.Data;
using HusOverblik.Enum;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;


namespace HusOverblik.Model
{
    public class HouseholdMember
    {
        public int Id { get; set; }

        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

        public ApplicationUser? ApplicationUser { get; set; }

        [Required]
        public int HouseholdId { get; set; }

        public Household? Household { get; set; }

        public HouseholdRole Role { get; set; } = HouseholdRole.Member;

    }
}
