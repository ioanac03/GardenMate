using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class CommentEntity:BaseEntity
    {
        [ForeignKey(nameof(IdTip))]
        public required Guid IdTip { get; set; }

        [ForeignKey(nameof(IdUser))]
        public required Guid IdUser { get; set; }
        public required string Description { get; set; }
        public required DateOnly Date { get; set; }

        public UserEntity? User { get; set; }
    }
}
