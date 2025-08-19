using Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Concrete
{
    [Table("retrocategories")]
    public class RetroCategory : IEntity
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("retroid")]
        public Guid RetroId { get; set; }

        [Column("categoryid")]
        public Guid CategoryId { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        public virtual Category Category { get; set; }
    }
}
