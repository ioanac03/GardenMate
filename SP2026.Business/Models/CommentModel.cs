using System;

namespace SP2026.Business.Models
{
    public class CommentModel
    {
        public Guid Id { get; set; }
        public Guid IdTip { get; set; }
        public Guid IdUser { get; set; }
        public string Description { get; set; }
        public DateOnly Date { get; set; }
        public UserModel? User { get; set; }
    }
}
