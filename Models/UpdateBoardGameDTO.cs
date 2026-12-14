using System.ComponentModel.DataAnnotations;

namespace ASP26121401.Models
{
    public class UpdateBoardGameDTO
    {
        [Required(ErrorMessage = "A cím megadása kötelező.")]
        [StringLength(80, ErrorMessage = "A cím legfeljebb 80 karakter hosszú lehet.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "A kiadó megadása kötelező.")]
        [StringLength(50, ErrorMessage = "A kiadó neve legfeljebb 50 karakter hosszú lehet.")]
        public string Publisher { get; set; } = null!;

        [Range(1, 10, ErrorMessage = "A játékosok legkisebb száma 1 és 10 között lehet.")]
        public int MinPlayers { get; set; }

        [Range(1, 20, ErrorMessage = "A játékosok legnagyobb száma 1 és 20 között lehet.")]
        public int MaxPlayers { get; set; }

        [Range(5, 300, ErrorMessage = "A játékidő 5 és 300 perc között lehet.")]
        public int PlayingTime { get; set; }

        [Range(3, 18, ErrorMessage = "A korhatár 3 és 18 év között lehet.")]
        public int MinAge { get; set; }

        public bool IsAvailable { get; set; }
    }
}
