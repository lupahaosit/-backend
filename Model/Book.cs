using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model
{
    [Table("Book")]
    public class Book
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [JsonProperty("id")]
        public required string Id { get; set; }

        [Column("Title")]
        [Required]
        [MaxLength(500)]
        [JsonProperty("title")]
        public required string Title { get; set; }

        [Column("Subtitle")]
        [MaxLength(500)]
        [JsonProperty("subtitle")]
        public string? Subtitle { get; set; }

        [Column("FirstPublishDate")]
        [MaxLength(20)]
        [JsonProperty("firstPublishDate")]
        public string? FirstPublishDate { get; set; }

        [Column("Description")]
        [MaxLength(1000)]
        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("authors")]
        public List<Author> Authors { get; set; } = [];

        [JsonProperty("subjects")]
        public List<BookSubject> BookSubjects { get; set; } = [];

        public List<Exhibition> Exhibitions { get; set; } = [];
    }
}

