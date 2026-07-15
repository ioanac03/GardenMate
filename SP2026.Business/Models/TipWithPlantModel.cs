using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;
namespace SP2026.Business.Models
{
    public class TipWithPlantModel
    {
        public Guid Id { get; set; }

        public Guid IdUser { get; set; }

        public Guid? IdImage { get; set; }

        public Guid IdPlant { get; set; }

        public required string Title { get; set; }

        public TipEntity.CategoryType Category { get; set; }

        public DateOnly Date { get; set; }

        public TipEntity.SeasonType Season { get; set; }

        public required string Instructions { get; set; }

        public string? Tools { get; set; }

        public string? BestTiming { get; set; }

        public string? CommonMistakes { get; set; }

        public required PlantModel Plant { get; set; }

        public List<CommentModel> Comments { get; set; } = [];

    }
}
