using System;
using System.Collections.Generic;
using System.Text;
using ClosedXML.Excel;
using Microsoft.Extensions.Configuration;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

namespace SP2026.Business.Services
{
    public class ContactReportService : IContactReportService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ContactReportService( HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public Task<List<ContactReportModel>> GetReportsAsync()
        {
            var filePath = _configuration["MicrosoftForms:ExcelPath"];

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new InvalidOperationException("The Microsoft Forms Excel path is not configured.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException( "The Microsoft Forms Excel file was not found.", filePath);
            }

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            using var memoryStream = new MemoryStream();

            stream.CopyTo(memoryStream);
            memoryStream.Position = 0;

            using var workbook = new XLWorkbook(memoryStream);

            var worksheet = workbook.Worksheets.FirstOrDefault();

            if (worksheet is null)
            {
                return Task.FromResult(new List<ContactReportModel>());
            }

            var headerRow = worksheet.FirstRowUsed();

            if (headerRow is null)
            {
                return Task.FromResult( new List<ContactReportModel>());
            }

            var emailColumn = FindColumn( headerRow, "Email adress");

            var topicColumn = FindColumn( headerRow, "What is this about?");

            var questionColumn = FindColumn( headerRow, "What is your question");

            if (emailColumn is null || topicColumn is null || questionColumn is null)
            {
                throw new InvalidOperationException(
                    "One or more required Excel columns could not be found."
                );
            }

            var reports = new List<ContactReportModel>();

            var lastRowNumber = worksheet.LastRowUsed()?.RowNumber() ?? headerRow.RowNumber();

            for (var rowNumber = headerRow.RowNumber() + 1; rowNumber <= lastRowNumber; rowNumber++)
            {
                var row = worksheet.Row(rowNumber);

                var email = row.Cell(emailColumn.Value).GetString().Trim();

                var topic = row.Cell(topicColumn.Value).GetString().Trim();

                var question = row.Cell(questionColumn.Value).GetString().Trim();

                if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(topic) && string.IsNullOrWhiteSpace(question))
                {
                    continue;
                }

                reports.Add(new ContactReportModel
                {
                    EmailAddress = email,
                    Topic = topic,
                    Question = question
                });
            }

            return Task.FromResult(reports);
        }

        private static int? FindColumn(IXLRow headerRow, params string[] possibleNames)
        {
            foreach (var cell in headerRow.CellsUsed())
            {
                var header = cell.GetString().Trim();

                var matches = possibleNames.Any(name =>
                    string.Equals(header,
                        name,
                        StringComparison.OrdinalIgnoreCase)
                );

                if (matches)
                {
                    return cell.Address.ColumnNumber;
                }
            }

            return null;
        }
    }
}
