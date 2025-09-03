using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracBakim.Entities.Entity
{
    public class MaintenanceTracking
    {
        [Key]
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
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "Araç seçimi zorunludur.")]
        [Display(Name = "Araç")]
        public int VehicleId { get; set; }

       
        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; } = null!;

      
        [NotMapped]
        public string FormattedCost => Cost.ToString("C2", new System.Globalization.CultureInfo("tr-TR")); // para birimini ayarlamak

        [NotMapped]
        public string FormattedDate => DateTime.ToString("dd.MM.yyyy HH:mm", new System.Globalization.CultureInfo("tr-TR")); // tarihi ayarlamak
    }
}
