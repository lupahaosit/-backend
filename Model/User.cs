using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookmasterServer.Model
{
    [Table("User")]
    public class User
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column("Username")]
        [Required]
        public required string Username { get; set; }

        [Column("Email")]
        [Required]
        public required string Email { get; set; }

        [Column("PasswordHash")]
        [Required]
        public required string PasswordHash { get; set; }
    }
}