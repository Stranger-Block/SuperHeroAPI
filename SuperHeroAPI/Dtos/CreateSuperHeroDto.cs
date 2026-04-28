using System.ComponentModel.DataAnnotations;

namespace SuperHeroAPI.Dtos
{
    public class CreateSuperHeroDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        public string Place { get; set; } = string.Empty;
    }
}
