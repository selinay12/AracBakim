using System;

namespace AracBakim.Entities.DTOs
{
    public class VehicleDetailDto
    {
        public int Id { get; set; }
        public string DoorNo { get; set; } = string.Empty;
        public string LineId { get; set; } = string.Empty;
        public string NumberPlate { get; set; } = string.Empty;
        public decimal TotalMaintenanceCost { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public int TotalMaintenanceCount { get; set; }
        
        // Display için kullanılacak property
        public string DisplayName => $"{NumberPlate} - {DoorNo} ({LineId})";
    }
}
