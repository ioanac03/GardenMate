using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadAsync(IFormFile file);
        FileDownloadResult? GetFile(string fileName);
    }
}
