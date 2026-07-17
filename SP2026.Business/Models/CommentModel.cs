namespace SP2026.Business.Models
{
    public class CommentModel
    {

        public required Guid IdUser { get; set; }
        public required Guid IdTip { get; set; }
        public required Guid Id { get; set; }
      
        public required string Description { get; set; }
    
        public DateOnly Date { get; set; }

        public UserModel? User { get; set; }
    }
}
