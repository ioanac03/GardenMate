using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class ImageEntity: BaseEntity
    {
        [ForeignKey(nameof(IdUser))]
        public required Guid IdUser { get; set; }

        [ForeignKey(nameof(IdPlant))]
        public required Guid IdPlant { get; set; }
        public required string FilePath { get; set; }
        public required string ContentType { get; set; }
        public required string FileName { get; set;  }
        public DateTime UploadedAt { get; set; }

    }
}
