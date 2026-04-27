using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SuperHeroAPI.Models
{
    public class SuperHero
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;

        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Place { get; set; } = string.Empty;
    }
}
