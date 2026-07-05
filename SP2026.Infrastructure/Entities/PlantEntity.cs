using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public enum SoilType
    {

        Clay,
        Silt,
        Peat,
        Chalk,
        Loam
    }

    public enum PlantLocation
    {
        Indoor,
        Outdoor
    }
    public class PlantEntity : BaseEntity
    {
       

        public required Guid IdUser { get; set; }
     //   public UserEntity User { get; set; }
        public required string Name { get; set; }
        public required SoilType SoilType { get; set; }
        public required DateOnly PlantingDate { get; set; }
        public required double TempMax { get; set; }
        public required double WaterQuantity { get; set; }
        public required PlantLocation Location { get; set; }

       
    }
}
