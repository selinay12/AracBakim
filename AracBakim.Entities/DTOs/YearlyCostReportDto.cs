using System;
using System.Collections.Generic;

namespace AracBakim.Entities.DTOs
{
    public class YearlyCostReportDto
    {
        public int Year { get; set; }
        public int TotalMaintenanceCount { get; set; }
        public int TotalCount { get; set; }
        public decimal TotalCost { get; set; }
        public int VehicleCount { get; set; }
        public decimal AverageCostPerMaintenance { get; set; }
        public decimal AverageCostPerVehicle { get; set; }
     
        public List<MonthlyCostDto> MonthlyCosts { get; set; } = new List<MonthlyCostDto>();
    
        public List<VehicleCostSummaryDto> VehicleCosts { get; set; } = new List<VehicleCostSummaryDto>();
        public List<VehicleCostSummaryDto> VehicleBreakdown { get; set; } = new List<VehicleCostSummaryDto>();
     
        public string FormattedTotalCost => TotalCost.ToString("C");
        public string FormattedAverageCostPerMaintenance => AverageCostPerMaintenance.ToString("C");
        public string FormattedAverageCostPerVehicle => AverageCostPerVehicle.ToString("C");
    }
    
    public class MonthlyCostDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int MaintenanceCount { get; set; }
        public int Count { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Cost { get; set; }
        public decimal AverageCost { get; set; }
        public string FormattedTotalCost => TotalCost.ToString("C");
        public string FormattedAverageCost => AverageCost.ToString("C");
    }
    
    public class VehicleCostSummaryDto
    {
        public int VehicleId { get; set; }
        public string VehicleDoorNo { get; set; } = string.Empty;
        public string VehicleNumberPlate { get; set; } = string.Empty;
        public int MaintenanceCount { get; set; }
        public int TotalCount { get; set; }
        public decimal TotalCost { get; set; }
        public decimal AverageCost { get; set; }
        public string FormattedTotalCost => TotalCost.ToString("C");
        public string FormattedAverageCost => AverageCost.ToString("C");
    }
}
