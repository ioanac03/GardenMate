using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Business.Models
{
    public class TipModel
    {
        public Guid Id { get; set; }

        public Guid IdUser { get; set; }
        public Guid? IdImage { get; set; }
        public List<Guid> IdsPlant { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public CategoryType Category { get; set; }
        public DateOnly Date { get; set; }

    }
}
