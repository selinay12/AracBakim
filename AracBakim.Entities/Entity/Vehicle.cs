using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracBakim.Entities.Entity
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kapı numarası zorunludur.")]
        [Display(Name = "Kapı No")]
        public string DoorNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        public int LineId { get; set; } 

        [ForeignKey("LineId")]
        public virtual Line Line { get; set; } = null!;

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string NumberPlate { get; set; } = string.Empty;

        public virtual ICollection<MaintenanceTracking> MaintenanceRecords { get; set; } = new List<MaintenanceTracking>();

      
        [NotMapped]
        public decimal TotalMaintenanceCost => MaintenanceRecords?.Sum(m => m.Cost) ?? 0;

        [NotMapped]
        public int TotalMaintenanceCount => MaintenanceRecords?.Count ?? 0;

        [NotMapped]
        public DateTime? LastMaintenanceDate =>(MaintenanceRecords != null && MaintenanceRecords.Any())
        ? MaintenanceRecords.Max(m => m.DateTime)
        : (DateTime?)null;

    }
}
