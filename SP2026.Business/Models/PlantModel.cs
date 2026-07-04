using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;

namespace SP2026.Business.Models
{
    public class PlantModel
    {
        public Guid Id { get; set; }

        public Guid IdUser { get; set; }

        public string Name { get; set; }

        public SoilType SoilType { get; set; }

        public DateOnly PlantingDate { get; set; }

        public double TempMax { get; set; }

        public double WaterQuantity { get; set; }

        public PlantLocation Location { get; set; }
    }
}
