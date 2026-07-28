using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces
{
    public interface IContactReportService
    {
        Task<List<ContactReportModel>> GetReportsAsync();
    }
}
