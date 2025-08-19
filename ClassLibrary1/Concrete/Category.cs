using Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Concrete
{
    [Table("categories")]
    public class Category : IEntity
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("created_at")]
        public DateTimeOffset? CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
