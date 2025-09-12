using System;
using System.Collections.Generic;

namespace AracBakim.Entities.DTOs
{
    public class ReportFilterDto
    {
        public int? VehicleId { get; set; }
        public int? Year { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
