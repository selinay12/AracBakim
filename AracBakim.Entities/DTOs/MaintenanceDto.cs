using System;
using System.ComponentModel.DataAnnotations;

namespace AracBakim.Entities.DTOs
{
    public class MaintenanceDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Bakım tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DateTime { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maliyet zorunludur.")]
        [Display(Name = "Maliyet")]
        [DataType(DataType.Currency)]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "Araç seçimi zorunludur.")]
        [Display(Name = "Araç")]
        public int VehicleId { get; set; }

        // Navigation property
        public VehicleDto? Vehicle { get; set; }

        // İlişkili veriler
        public string VehicleNumberPlate { get; set; } = string.Empty;
        public string VehicleDoorNo { get; set; } = string.Empty;
        public string VehicleLineId { get; set; } = string.Empty;

        // Formatlanmış veriler
        public string FormattedCost { get; set; } = string.Empty;
        public string FormattedDate { get; set; } = string.Empty;
        
        // Oluşturulma tarihi (veritabanında yok, sadece DTO'da)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class MaintenanceCreateDto
    {
        [Required(ErrorMessage = "Bakım tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DateTime { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maliyet zorunludur.")]
        [Display(Name = "Maliyet")]
        [DataType(DataType.Currency)]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "Araç seçimi zorunludur.")]
        [Display(Name = "Araç")]
        public int VehicleId { get; set; }
    }

    public class MaintenanceUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Bakım tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DateTime { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maliyet zorunludur.")]
        [Display(Name = "Maliyet")]
        [DataType(DataType.Currency)]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "Araç seçimi zorunludur.")]
        [Display(Name = "Araç")]
        public int VehicleId { get; set; }
    }
}
