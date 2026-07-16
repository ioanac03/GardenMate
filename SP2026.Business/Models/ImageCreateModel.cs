namespace SP2026.Business.Models
{
    // Modelul acesta este pentru a nu se afisa ID-ul in JSON, nu complica cu nimic clasele,
    // Doar trebuia sa schimb parametrii.
    public class ImageCreateModel
    {
        public string FileName { get; set; } 

        public string FilePath { get; set; }

        public string ContentType { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
