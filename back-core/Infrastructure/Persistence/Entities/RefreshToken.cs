using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Infrastructure.Persistence.Entities;

[Table("refresh_tokens")]
public class RefreshToken
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [MaxLength(64)]
    [Column("token_hash")]
    public required string TokenHash { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("access_token_id")]
    public Guid AccessTokenId { get; set; }

    [Column("expires_at")]
    public DateTimeOffset ExpiresAt { get; set; }

    public User User { get; set; } = null!;
}
