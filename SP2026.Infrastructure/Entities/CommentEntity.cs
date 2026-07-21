using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class CommentEntity : BaseEntity
    {
        public required string Description { get; set; }
        public required DateOnly Date { get; set; }

        public required TipEntity Tip { get; set; }

        public required UserEntity User { get; set; }
    }
}
