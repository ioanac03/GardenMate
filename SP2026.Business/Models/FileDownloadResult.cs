using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models
{
    public class FileDownloadResult
    {
        public string FilePath { get; }
        public string ContentType { get; }
        public string FileName { get; }

        public FileDownloadResult(string filePath, string contentType, string fileName)
        {
            FilePath = filePath;
            ContentType = contentType;
            FileName = fileName;
        }
    }
}
