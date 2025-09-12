using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracBakim.Entities.Entity
{
    public class Line
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Hat ID zorunludur.")]
        [Display(Name = "Hat ID")]
        [StringLength(20)]
        public string LineId { get; set; } = string.Empty;

        public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
