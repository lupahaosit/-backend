using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model
{
    [Table("Exhibition")]
    public class Exhibition
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [JsonProperty("id")]
        public required string Id { get; set; }

        [Column("Name")]
        [Required]
        [MaxLength(200)]
        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("books")]
        public List<Book> Books { get; set; } = [];
    }
}

