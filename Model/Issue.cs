using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model
{
    [Table("Issue")]
    public class Issue
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [JsonProperty("id")]
        public string Id { get; set; } = null!;

        [Column("CustomerId")]
        [Required]
        [JsonProperty("customerId")]
        public required string CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        [Required]
        [JsonProperty("customer")]
        public required Customer Customer { get; set; }

        [Column("BookId")]
        [Required]
        [JsonProperty("bookId")]
        public required string BookId { get; set; }

        [ForeignKey("BookId")]
        [Required]
        [JsonProperty("book")]
        public required Book Book { get; set; }

        [Column("DateOfIssue")]
        [Required]
        [JsonProperty("dateOfIssue")]
        public required DateTime DateOfIssue { get; set; }

        [Column("ReturnUntil")]
        [Required]
        [JsonProperty("returnUntil")]
        public required DateTime ReturnUntil { get; set; }

        [Column("ReturnDate")]
        [JsonProperty("returnDate")]
        public DateTime? ReturnDate { get; set; }

        [Column("RenewCount")]
        [Required]
        [JsonProperty("renewCount")]
        public int RenewCount { get; set; } = 0;

        public bool IsOpen => ReturnDate == null;

        public bool IsOverdue => (DateTime.Compare(DateTime.Now, ReturnUntil) >= 0 && IsOpen) ||
            ReturnDate != null && DateTime.Compare((DateTime)ReturnDate, ReturnUntil) >= 0 && !IsOpen;
    }
}
