namespace SP2026.Infrastructure.Entities
{
    public class TipEntity : BaseEntity
    {
        public enum CategoryType
        {
            Watering,
            Fertilizing,
            Pruning,
            Repotting,
            PestControl,
            GeneralCare
        }

        //FK
        public required Guid IdUser { get; set; }
        public Guid? IdImage { get; set; }
        public required Guid IdPlant { get; set; }

        //Atributes
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required CategoryType Category { get; set; }
        public required DateOnly Date { get; set; }

        public List<CommentEntity> Comments { get; set; }

    }
}
