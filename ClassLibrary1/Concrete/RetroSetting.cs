using Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Concrete
{
    [Table("retrosettings")]
    public class RetroSetting : IEntity
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("retroid")]
        public Guid RetroId { get; set; }

        [Column("key")]
        public string? Key { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("value")]
        public string? Value { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
