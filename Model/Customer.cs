using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model;


[Table("Customer")]
public class Customer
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

    [Column("Address")]
    [Required]
    [MaxLength(300)]
    [JsonProperty("address")]
    public required string Address { get; set; }

    [Column("Zip")]
    [Required]
    [MaxLength(20)]
    [JsonProperty("zip")]
    public required string Zip { get; set; }

    [Column("City")]
    [Required]
    [MaxLength(100)]
    [JsonProperty("city")]
    public required string City { get; set; }

    [Column("Phone")]
    [MaxLength(50)]
    public string? Phone { get; set; }

    [Column("Email")]
    [MaxLength(254)]
    public string? Email { get; set; }
}
