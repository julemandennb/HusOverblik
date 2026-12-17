using HusOverblik.Shared.DTO.Zoner;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HusOverblik.Shared.DTO.TemperatureType
{
    public class TemperatureTypeDto : BaseEntityDto
    {
        [Required]
        [StringLength(150)]
        public string? Name { get; set; }

        public ICollection<ZonerDto>? Zoners { get; set; }
    }
}
