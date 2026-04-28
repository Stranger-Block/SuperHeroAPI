using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SuperHeroAPI.Models
{
    public class SuperHero
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}".Trim();
        [Required, StringLength(100)]
        public string Place { get; set; } = string.Empty;
    }
}
