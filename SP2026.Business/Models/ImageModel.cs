using System;
using System.Collections.Generic;
using System.Text;
using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Business.Models
{
    public class ImageModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }

    }
}
