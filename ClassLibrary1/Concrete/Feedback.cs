using Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Concrete
{
    [Table("feedbacks")]
    public class Feedback : IEntity
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("retroid")]
        public Guid RetroId { get; set; }

        [Column("categoryid")]
        public Guid CategoryId { get; set; }

        [Column("content")]
        public string? Content { get; set; }

        [Column("score")]
        public int? Score { get; set; }

        [Column("isdelete")]
        public bool IsDeleted { get; set; } 

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
