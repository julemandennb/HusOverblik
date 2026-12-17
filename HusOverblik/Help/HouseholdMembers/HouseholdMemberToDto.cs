using HusOverblik.Help.Households;
using HusOverblik.Help.Zoners;
using HusOverblik.Model;
using HusOverblik.Shared.DTO.Household;
using HusOverblik.Shared.DTO.HouseholdMember;

namespace HusOverblik.Help.HouseholdMembers
{
    internal static class HouseholdMemberToDto
    {
        internal static HouseholdMemberDto ToDto(HouseholdMember member)
        {
            return new HouseholdMemberDto
            {
                Uuid = member.Uuid,
                Name = member.ApplicationUser?.UserName ?? "",
                ApplicationUserId = member.ApplicationUserId ?? "",
                Role = member.Role,

                Household = null

            };
        }

        internal static HouseholdMemberDto ToDetailedDto(HouseholdMember member)
        {
            return ToAddDto(
                member,
                addHousehold: true
                );
        }

        internal static HouseholdMemberDto ToAddDto(
             HouseholdMember member,
             bool addHousehold = false)
        {
            return new HouseholdMemberDto
            {
                Uuid = member.Uuid,
                Name = member.ApplicationUser?.UserName ?? "",
                ApplicationUserId = member.ApplicationUserId ?? "",
                Role = member.Role,

                Household = addHousehold && member.Household != null ? HouseholdToDto.ToDto(member.Household) : null
            };
        }
    }
}
