using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Business.Models
{
    public class TipCreateModel
    {
        public required string Title { get; set; }
        public required string Instructions { get; set; }
        public string? Tools { get; set; }
        public string? BestTiming { get; set; }
        public string? CommonMistakes { get; set; }
    }
}
