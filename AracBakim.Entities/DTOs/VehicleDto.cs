using AracBakim.Entities.Entity;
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
       
        public int LineId { get; set; }

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string NumberPlate { get; set; } = string.Empty;

        [NotMapped]
        public string DisplayName => $"{DoorNo} - {NumberPlate} ({LineId})";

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
        public int LineId { get; set; }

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
        public int LineId { get; set; }

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string NumberPlate { get; set; } = string.Empty;
    }
}
