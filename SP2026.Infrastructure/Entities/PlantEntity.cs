using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    // Daca las gol blocul de la Enum-uri se va alege automat prima optiune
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

    public enum PlantType
    {
        Succulent,
        Cactus,
        Flower,
        Vegetable,
        Herb,
        Tree,
        Shrub,
        Fern,
        Vine,
        Other
    }

    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    public enum Water
    {
        Daily,
        FourTimesAWeek,
        TwiceAWeek,
        Monthly
    }

    public class PlantEntity : BaseEntity
    {

        [ForeignKey(nameof(IdUser))]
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
