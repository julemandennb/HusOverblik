using HusOverblik.Data;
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


        [Required]
        public string RoleID { get; set; } = string.Empty;

        public IdentityRole? Role { get; set; }

    }
}
