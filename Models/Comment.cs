using System.ComponentModel.DataAnnotations;
using System;

namespace BlogDemo.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; }

        public int PostId { get; set; }

        public string UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Post Post { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}