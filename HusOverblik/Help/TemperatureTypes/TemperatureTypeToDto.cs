using HusOverblik.Help.HouseholdMembers;
using HusOverblik.Help.Zoners;
using HusOverblik.Model;
using HusOverblik.Shared.DTO.Household;
using HusOverblik.Shared.DTO.TemperatureType;

namespace HusOverblik.Help.TemperatureTypes
{
    internal static class TemperatureTypeToDto
    {

        internal static TemperatureTypeDto ToDto(TemperatureType temp)
        {
            return new TemperatureTypeDto
            {
                Uuid = temp.Uuid,
                Name = temp.Name ?? "",
                Zoners = null
            };
        }

        internal static TemperatureTypeDto ToDetailedDto(TemperatureType temp)
        {
            return ToAddDto(
                temp,
                addZoners: true
                );
        }

        internal static TemperatureTypeDto ToAddDto(
             TemperatureType temp,
             bool addZoners = false)
        {
            return new TemperatureTypeDto
            {
                Uuid = temp.Uuid,
                Name = temp.Name ?? "",

                Zoners = addZoners && temp.Zoners != null ? temp.Zoners.Select(ZonerToDto.ToDto).ToList() : null
            };
        }
    }
}
