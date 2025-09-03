using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracBakim.Entities.DTOs
{
    public class VehicleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kapı numarası zorunludur.")]
        [Display(Name = "Kapı No")]
        public string DoorNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        public string LineId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string NumberPlate { get; set; } = string.Empty;

        // Display Name property
        [NotMapped]
        public string DisplayName => $"{DoorNo} - {NumberPlate} ({LineId})";

        // İlişkili veriler
        public decimal TotalMaintenanceCost { get; set; } 
        public int TotalMaintenanceCount { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public List<MaintenanceDto> MaintenanceRecords { get; set; } = new List<MaintenanceDto>();
    }

    public class VehicleCreateDto
    {
        [Required(ErrorMessage = "Kapı numarası zorunludur.")]
        [Display(Name = "Kapı No")]
        public string DoorNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        public string LineId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string NumberPlate { get; set; } = string.Empty;
    }

    public class VehicleUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kapı numarası zorunludur.")]
        [Display(Name = "Kapı No")]
        public string DoorNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        public string LineId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string NumberPlate { get; set; } = string.Empty;
    }
}
