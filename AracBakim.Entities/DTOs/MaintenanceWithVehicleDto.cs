using System;

namespace AracBakim.Entities.DTOs
{
    public class MaintenanceWithVehicleDto
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime DateTime { get; set; }
        public decimal Cost { get; set; }
        public string Description { get; set; } = string.Empty;  
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string VehicleDoorNo { get; set; } = string.Empty;
        public int VehicleLineId { get; set; }
        public string VehicleNumberPlate { get; set; } = string.Empty;
    }
}
