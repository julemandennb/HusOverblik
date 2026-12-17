using HusOverblik.Shared.DTO.Household;
using HusOverblik.Shared.DTO.TemperatureType;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HusOverblik.Shared.DTO.Zoner
{
    public class ZonerDto: BaseEntityDto
    {
        [Required]
        [StringLength(150)]
        public string? Name { get; set; }

        [Required]
        public TemperatureTypeDto? TemperatureType { get; set; }

        [Required]
        public HouseholdDto? Household { get; set; }
    }
}
