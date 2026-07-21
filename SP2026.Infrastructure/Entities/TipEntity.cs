using System.ComponentModel.DataAnnotations.Schema;
using SP2026.Infrastructure.Enums;
namespace SP2026.Infrastructure.Entities
{
    public class TipEntity : BaseEntity
    {
        public required string Title { get; set; }
        public required CategoryType Category { get; set; }
        public required DateOnly Date { get; set; }
        public required SeasonType Season { get; set; }
        public required string Instructions { get; set; }
        public string? Tools { get; set; }
        public string? BestTiming { get; set; }
        public string? CommonMistakes { get; set; }
        public required UserEntity User { get; set; }
        public required PlantEntity Plant { get; set; }
        public ImageEntity? Image { get; set; }
    }
}
