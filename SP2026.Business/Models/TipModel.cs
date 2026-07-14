using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Business.Models
{
    public class TipModel
    {
        public required Guid Id { get; set; }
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
        public List<CommentModel>? Comments { get; set; }

    }
}
