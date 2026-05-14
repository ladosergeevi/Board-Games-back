using System.ComponentModel.DataAnnotations;

namespace Board_Games.DTO_s.GamesDto
{
    public class GamesResponseDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "GamesName is required!")]
        [StringLength(20, ErrorMessage = "GamesName is too long!")]
        public string GamesName { get; set; }

        [Required(ErrorMessage = "Discription  is required!")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required!")]
        [Range(1, 1000, ErrorMessage = "Price must be between 1 and 1000")]
        public int Price { get; set; }
        public string imglink { get; set; }
    }
}
