using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model;


[Table("BookCover")]
public class BookCover
{
    [Column("Id")]
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [JsonProperty("id")]
    public required string Id { get; set; }

    [Column("BookId")]
    [Required]
    [JsonProperty("bookId")]
    public required string BookId { get; set; }

    [ForeignKey("BookId")]
    [JsonProperty("book")]
    public required Book Book { get; set; }

    [Column("FileName")]
    [Required]
    [JsonProperty("fileName")]
    public required string FileName { get; set; }

    public string GetFilePath => $"/staticdata/media/books/{BookId}/{FileName}";
}
