using Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Concrete
{
    [Table("retros")]
    public class Retro : IEntity
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("teamid")]
        public Guid TeamId { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
