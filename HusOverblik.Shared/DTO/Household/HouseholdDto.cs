using HusOverblik.Shared.DTO.HouseholdMember;
using HusOverblik.Shared.DTO.Zoner;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HusOverblik.Shared.DTO.Household
{
    public class HouseholdDto : BaseEntityDto
    {
        [Required]
        [StringLength(150)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        public ICollection<HouseholdMemberDto>? Members { get; set; }

        public ICollection<ZonerDto>? Zoners { get; set; }
    }
}
