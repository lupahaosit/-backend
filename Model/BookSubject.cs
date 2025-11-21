using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model;


[Table("BookSubject")]
public class BookSubject
{
    [Column("Id")]
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [JsonProperty("id")]
    public required string Id { get; set; }

    [Column("Subject")]
    [Required]
    [MaxLength(400)]
    [JsonProperty("subject")]
    public required string Subject { get; set; }

    public List<Book> Books { get; set; } = [];
}
