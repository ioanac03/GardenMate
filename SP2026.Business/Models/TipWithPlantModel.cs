using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;

namespace SP2026.Business.Models
{
    public class TipWithPlantModel
    {
        public Guid Id { get; set; }

        
        public Guid IdUser { get; set; }

        public Guid? IdImage { get; set; }

        public Guid IdPlant { get; set; }

        public required string Title { get; set; }

        public CategoryType Category { get; set; }

        public DateOnly Date { get; set; }

        public SeasonType Season { get; set; }

        public required string Instructions { get; set; }

        public string? Tools { get; set; }

        public string? BestTiming { get; set; }

        public string? CommonMistakes { get; set; }

        public required PlantModel Plant { get; set; }

        public List<CommentModel> Comments { get; set; }

        //to get all the info about the user
        public UserModel? User { get; set; }

    }
}
