using HusOverblik.Model;
using Microsoft.AspNetCore.Identity;

namespace HusOverblik.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public ICollection<HouseholdMember> HouseholdMembers { get; set; } = new List<HouseholdMember>();
    }

}
