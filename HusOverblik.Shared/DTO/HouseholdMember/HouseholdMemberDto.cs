using HusOverblik.Shared.DTO.Household;
using HusOverblik.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace HusOverblik.Shared.DTO.HouseholdMember
{
    public class HouseholdMemberDto: BaseEntityDto
    {
        public string? Name { get; set; }

        public string? ApplicationUserId { get; set; }

        public HouseholdDto? Household { get; set; }

        public HouseholdRole Role { get; set; }
    }
}
