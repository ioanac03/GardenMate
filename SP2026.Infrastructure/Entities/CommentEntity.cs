using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class CommentEntity:BaseEntity
    {
        public required string Description { get; set; }
        public required DateOnly Date { get; set; }

        //FK
        public required Guid IdUser { get; set; }
        public required Guid IdTip { get; set; }

        
        //public UserEntity? User { get; set; }
       // public TipEntity? Tip { get; set; }


    }
}
