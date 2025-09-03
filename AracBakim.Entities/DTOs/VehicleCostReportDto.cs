using System;
using System.Collections.Generic; // Added for List

namespace AracBakim.Entities.DTOs
{
    public class VehicleCostReportDto
    {
        public int VehicleId { get; set; }
        public string VehicleDoorNo { get; set; } = string.Empty;
        public string VehicleNumberPlate { get; set; } = string.Empty;
        public string VehicleLineId { get; set; } = string.Empty;
        public int MaintenanceCount { get; set; }
        public int TotalMaintenanceCount { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalMaintenanceCost { get; set; }
        public decimal AverageCost { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? FirstMaintenanceDate { get; set; }
        
        // Aylık maliyetler
        public List<MonthlyCostDto> MonthlyCosts { get; set; } = new List<MonthlyCostDto>();
        
        // Formatlanmış veriler
        public string FormattedTotalCost => TotalCost.ToString("C");
        public string FormattedAverageCost => AverageCost.ToString("C");
        public string FormattedLastMaintenanceDate => LastMaintenanceDate?.ToString("dd/MM/yyyy") ?? "Bakım Yok";
        public string FormattedFirstMaintenanceDate => FirstMaintenanceDate?.ToString("dd/MM/yyyy") ?? "Bakım Yok";
    }
}
