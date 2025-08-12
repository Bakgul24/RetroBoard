using Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Concrete
{
    [Table("comments")]
    public class Comment : IEntity
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("feedbackid")]
        public Guid FeedbackId { get; set; }

        [Column("content")]
        public string? Content { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
