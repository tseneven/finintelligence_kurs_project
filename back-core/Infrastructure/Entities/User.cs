using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Infrastructure.Entities
{
    [Table("users")]
    public class User : StandardEntity
    {
        [Key]
        [Column("user_id")]
        public override int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("hash_password")]
        public string HashPassword { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("salt")]
        public string Salt { get; set; }
        
        public ICollection<Portfolio> Portfolios { get; set; } = [];
    }
}
