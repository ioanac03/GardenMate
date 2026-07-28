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

        public async Task<List<ContactReportModel>> GetReportsAsync()
        {
            var excelUrl = _configuration["MicrosoftForms:ExcelUrl"];

            if (string.IsNullOrWhiteSpace(excelUrl))
            {
                throw new InvalidOperationException("The Microsoft Forms Excel URL is not configured.");
            }

            using var response = await _httpClient.GetAsync(excelUrl);

            var contentType = response.Content.Headers.ContentType?.MediaType;
            var finalUrl = response.RequestMessage?.RequestUri;

            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Content-Type: {contentType}");
            Console.WriteLine($"Final URL: {finalUrl}");

            response.EnsureSuccessStatusCode();

            await using var excelStream = await response.Content.ReadAsStreamAsync();

            using var workbook = new XLWorkbook(excelStream);

            var worksheet = workbook.Worksheets.FirstOrDefault();

            if (worksheet is null)
            {
                return [];
            }

            var headerRow = worksheet.FirstRowUsed();

            if (headerRow is null)
            {
                return [];
            }

            var emailColumn = FindColumn( headerRow, "Email Adress");

            var topicColumn = FindColumn(headerRow,"What's this about?");

            var questionColumn = FindColumn(headerRow,"Your Question");

            if (emailColumn is null || topicColumn is null ||questionColumn is null )
            {
                throw new InvalidOperationException( "One or more required Excel columns could not be found.");
            }

            var reports = new List<ContactReportModel>();

            var lastRowNumber = worksheet.LastRowUsed()?.RowNumber() ?? headerRow.RowNumber();

            for (var rowNumber = headerRow.RowNumber() + 1;rowNumber <= lastRowNumber; rowNumber++)
            {
                var row = worksheet.Row(rowNumber);

                var email = row.Cell(emailColumn.Value).GetString().Trim();

                var topic = row.Cell(topicColumn.Value).GetString().Trim();

                var question = row.Cell(questionColumn.Value).GetString().Trim();

                if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(topic) && string.IsNullOrWhiteSpace(question)
                )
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

            return reports;
        }

        private static int? FindColumn(IXLRow headerRow, params string[] possibleNames)
        {
            foreach (var cell in headerRow.CellsUsed())
            {
                var header = cell.GetString().Trim();

                var matches = possibleNames.Any(name =>
                    string.Equals(
                        header,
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
