using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model
{
    [Table("Author")]
    public class Author
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [JsonProperty("id")]
        public required string Id { get; set; }

        [Column("Name")]
        [Required]
        [MaxLength(100)]
        [JsonProperty("name")]
        public required string Name { get; set; }

        [Column("BirthDate")]
        [MaxLength(20)]
        [JsonProperty("birthDate")]
        public string? BirthDate { get; set; }

        [Column("DeathDate")]
        [MaxLength(20)]
        [JsonProperty("deathDate")]
        public string? DeathDate { get; set; }

        [Column("Bio")]
        [JsonProperty("bio")]
        public string? Bio { get; set; }

        [Column("Wikipedia")]
        [JsonProperty("wikipedia")]
        [MaxLength(255)]
        public string? Wikipedia { get; set; }

        [JsonProperty("books")]
        public List<Book> Books { get; set; } = [];
    }
}
