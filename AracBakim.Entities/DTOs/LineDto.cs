using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracBakim.Entities.DTOs
{
    public class LineDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        [StringLength(20, ErrorMessage = "Hat ID en fazla 20 karakter olabilir.")]
        public string LineId { get; set; } = string.Empty;

        [NotMapped]
        public string DisplayName => $"Hat {LineId}";
        public int VehicleCount { get; set; }
        public decimal TotalMaintenanceCost { get; set; }
        public int TotalMaintenanceCount { get; set; }
    }

    public class LineCreateDto
    {
        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        [StringLength(20, ErrorMessage = "Hat ID en fazla 20 karakter olabilir.")]
        public string LineId { get; set; } = string.Empty;
    }

    public class LineUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        [StringLength(20, ErrorMessage = "Hat ID en fazla 20 karakter olabilir.")]
        public string LineId { get; set; } = string.Empty;
    }

    public class LineWithVehiclesDto
    {
        public int Id { get; set; }
        public string LineId { get; set; } = string.Empty;
        public List<VehicleDto> Vehicles { get; set; } = new List<VehicleDto>();
        
        [NotMapped]
        public string DisplayName => $"Hat {LineId}";
        
        [NotMapped]
        public int VehicleCount => Vehicles?.Count ?? 0;
    }
}
