using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class ImageEntity: BaseEntity
    {
        //user id as fk
        public Guid UserId { get; set; }
        public required string FilePath { get; set; }
        public required string ContentType { get; set; }
        public required string FileName { get; set;  }

        public DateTime UploadedAt { get; set; }

        public UserEntity? User { get; set; }
    }
}
