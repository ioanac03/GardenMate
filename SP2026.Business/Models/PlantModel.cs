using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
namespace SP2026.Business.Models
{
    public class PlantModel
    {
        public required Guid Id { get; set; }
        public required Guid IdUser { get; set; }
        public required string Name { get; set; }
        public required SoilType SoilType { get; set; }
        public required DateOnly PlantingDate { get; set; }
        public required double TempMax { get; set; }
        public required Water WaterFrequency { get; set; }
        public required PlantLocation Location { get; set; }
        public required PlantType PlantType { get; set; }
        public required Difficulty Difficulty { get; set; }
    }
}
