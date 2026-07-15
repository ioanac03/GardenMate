using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models
{
    // Modelul acesta este pentru a nu se afisa ID-ul in JSON, nu complica cu nimic clasele,
    // Doar trebuia sa schimb parametrii.
    public class ImageCreateModel
    {
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
}
