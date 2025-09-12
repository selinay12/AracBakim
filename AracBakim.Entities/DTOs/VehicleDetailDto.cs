using System;

namespace AracBakim.Entities.DTOs
{
    public class VehicleDetailDto
    {
        public int Id { get; set; }
        public string DoorNo { get; set; } = string.Empty;
        public int LineId { get; set; }
        public string LineName { get; set; } = string.Empty; 
        public string NumberPlate { get; set; } = string.Empty;
        public decimal TotalMaintenanceCost { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public int TotalMaintenanceCount { get; set; }
        public string DisplayName => $"{NumberPlate} - {DoorNo} ({LineName})";
    }
}
