using System.ComponentModel.DataAnnotations;

namespace ChristmasTreeLotAPI.Models
{
    public class UpdateTreeDTO
    {
        public bool IsSold { get; set; }

        [Required(ErrorMessage = "A fajta megadása kötelező.")]
        [StringLength(40, ErrorMessage = "A fajta legfeljebb 40 karakter lehet.")]
        public string Species { get; set; } = string.Empty;
        [Required(ErrorMessage = "A termelő megadása kötelező.")]
        [StringLength(50, ErrorMessage = "A termelő neve legfeljebb 50 karakter lehet.")]
        public string Grower { get; set; } = string.Empty;
        [Range(50, 400, ErrorMessage = "A magasság 50 és 400 cm között lehet.")]
        public int HeightCm { get; set; }
        [Range(1000, 200000, ErrorMessage = "Az ár 1000 és 200000 Ft között lehet.")]
        public int Price { get; set; }
        public bool IsPotted { get; set; }
    }
}
