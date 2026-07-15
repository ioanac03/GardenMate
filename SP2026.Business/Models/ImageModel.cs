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

        // public string OriginalFileName { get; set; } = string.Empty;
        // De adaugat in viitor, ca utilizatorul in cazul in care vrea sa vada numele pozei sa nu arate asa : 743298hG, ci un nume mai sugestiv, de exemplu: "trandafir.jpg"
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }

    }
}
