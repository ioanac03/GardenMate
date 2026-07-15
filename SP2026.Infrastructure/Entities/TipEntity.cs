using System.ComponentModel.DataAnnotations.Schema;

namespace SP2026.Infrastructure.Entities
{
    public class TipEntity : BaseEntity
    {
        // Daca las gol blocul de la Enum-uri se va alege automat prima optiune
        public enum CategoryType
        {
            Watering,
            Fertilizing,
            Pruning,
            Repotting,
            PestControl,
            GeneralCare
        }
        public enum SeasonType
        {
            Spring,
            Summer,
            Autumn,
            Winter
        }


        [ForeignKey(nameof(IdUser))]
        public required Guid IdUser { get; set; }
        public Guid? IdImage { get; set; }
        public required Guid IdPlant { get; set; }
        public required string Title { get; set; }
        public required CategoryType Category { get; set; }
        public required DateOnly Date { get; set; }
        public required SeasonType Season { get; set; }
        public required string Instructions { get; set; }
        public string? Tools { get; set; }
        public string? BestTiming { get; set; }   
        public string? CommonMistakes { get; set; }
        public PlantEntity? Plant { get; set; }
    }
}
