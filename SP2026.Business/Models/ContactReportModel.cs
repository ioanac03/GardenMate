using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SP2026.Business.Models
{
    public class ContactReportModel
    {
        public string EmailAddress { get; set; }
        public string Topic { get; set; }
        public string Question { get; set; }
    }
}
