using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
namespace SP2026.Business.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadsPath;
        private static readonly IDictionary<string, string> contentTypesByExtension = new Dictionary<string, string>()
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg"},
            { ".png", "image/png" },
            { ".pdf", "application/pdf" }
        };

        public FileService(IWebHostEnvironment env)
        {
            var webRootPath = env.WebRootPath
                ?? Path.Combine(env.ContentRootPath, "wwwroot");

            _uploadsPath = Path.Combine(webRootPath, "uploads", "images");

            Directory.CreateDirectory(_uploadsPath);
        }

        //public FileDownloadResult? GetFile(string fileName)
        //{
        //    var filePath = Path.Combine(_uploadsPath, fileName);

        //    if (!File.Exists(filePath))
        //        return null;

        //    var contentType = contentTypesByExtension.TryGetValue(Path.GetExtension(fileName).ToLowerInvariant(), out var value) ? value : "application/octet-stream";

        //    return new FileDownloadResult(filePath, contentType, fileName);
        //}

        public FileDownloadResult? GetFile(string fileName)
        {
            var filePath = Path.Combine(_uploadsPath, fileName);

            Console.WriteLine($"Looking for file at: {filePath}");

            if (!File.Exists(filePath))
            {
                return null;
            }

            var contentType = contentTypesByExtension.TryGetValue(
                Path.GetExtension(fileName).ToLowerInvariant(),
                out var value)
                ? value
                : "application/octet-stream";

            return new FileDownloadResult { FilePath = filePath, ContentType = contentType, FileName = fileName };
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(_uploadsPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }
    }
}
