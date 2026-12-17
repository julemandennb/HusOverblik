using HusOverblik.Help.HouseholdMembers;
using HusOverblik.Help.Households;
using HusOverblik.Help.TemperatureTypes;
using HusOverblik.Model;
using HusOverblik.Shared.DTO.Household;
using HusOverblik.Shared.DTO.Zoner;

namespace HusOverblik.Help.Zoners
{
    internal static class ZonerToDto
    {
        internal static ZonerDto ToDto(Zoner zoner)
        {
            return new ZonerDto
            {
                Uuid = zoner.Uuid,
                Name = zoner.Name ?? "",

                TemperatureType = null,
                Household = null
            };
        }

        internal static ZonerDto ToDetailedDto(Zoner zoner)
        {
            return ToAddDto(
                zoner,
                addTemperatureType: true,
                addHousehold: true
                );
        }

        internal static ZonerDto ToAddDto(
          Zoner zoner,
          bool addTemperatureType = false,
          bool addHousehold = false)
        {
            return new ZonerDto
            {
                Uuid = zoner.Uuid,
                Name = zoner.Name ?? "",

                TemperatureType = addTemperatureType && zoner.TemperatureType != null ? TemperatureTypeToDto.ToDto(zoner.TemperatureType) : null,
                Household = addHousehold && zoner.Household != null ? HouseholdToDto.ToDto(zoner.Household) : null
            };
        }
    }
}
