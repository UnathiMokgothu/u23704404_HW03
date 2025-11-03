using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23704404_HW03.Models
{
    public class SalesReportView
    {
        public string ReportType { get; set; }           // Selected report type
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? CustomerId { get; set; }
        public int? StaffId { get; set; }

        public List<ChartDataPoint> ChartData { get; set; }
        public List<SaleEntry> TableData { get; set; }

        public List<ReportFile> SavedReports { get; set; }
    }

    public class ChartDataPoint
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }

    public class SaleEntry
    {
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string StaffName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Price { get; set; }
    }

    public class ReportFile
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public DateTime CreatedOn { get; set; }
        public string FilePath { get; set; }
    }
}