using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Business.Models
{

    public class ImageModel
    {
        public Guid Id { get; set; }
        public Guid IdUser { get; set; }

        public Guid IdPlant { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }

        public string ContentType { get; set; } 
        public DateTime UploadedAt { get; set; }

    }
}
