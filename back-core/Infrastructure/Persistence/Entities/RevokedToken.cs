using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Infrastructure.Persistence.Entities;

[Table("revoked_tokens")]
public class RevokedToken
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("jti")]
    public Guid Jti { get; set; }

    [Column("expires_at")]
    public DateTimeOffset ExpiresAt { get; set; }
}
