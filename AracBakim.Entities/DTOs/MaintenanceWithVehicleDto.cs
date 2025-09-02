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
        
        // Oluşturulma tarihi (veritabanında yok, sadece DTO'da)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Vehicle information
        public string VehicleDoorNo { get; set; } = string.Empty;
        public string VehicleLineId { get; set; } = string.Empty;
        public string VehicleNumberPlate { get; set; } = string.Empty;
    }
}
