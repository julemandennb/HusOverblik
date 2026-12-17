using HusOverblik.Shared.DTO.Household;
using HusOverblik.Model;
using HusOverblik.Help.HouseholdMembers;
using HusOverblik.Help.Zoners;

namespace HusOverblik.Help.Households
{
    internal static class HouseholdToDto
    {
        internal static HouseholdDto ToDto(Household household)
        {
            return new HouseholdDto
            {
                Uuid = household.Uuid,
                Name = household.Name ?? "",
                Address = household.Address ?? "",


                Members = null,
                Zoners = null
            };
        }

        internal static HouseholdDto ToDetailedDto(Household household)
        {
            return ToAddDto(
                household,
                addMembers: true,
                addZoners: true
                );
        }

        internal static HouseholdDto ToAddDto(
         Household household,
         bool addMembers = false,
         bool addZoners = false)
        {
            return new HouseholdDto
            {
                Uuid = household.Uuid,
                Name = household.Name ?? "",
                Address = household.Address ?? "",

                Members = addMembers && household.Members != null ? household.Members.Select(HouseholdMemberToDto.ToDto).ToList() : null,
                Zoners = addZoners && household.Zoners != null ? household.Zoners.Select(ZonerToDto.ToDto).ToList() : null
            };
        }
    }
}
