using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BlogDemo.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string AuthorId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsPublished { get; set; }
        //public string PhotoUrl { get; set; }
        public PostCategory Category
        {
            get;
            set
            ;
        }

        public virtual ApplicationUser Author { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Like> Likes { get; set; }
        public virtual ICollection<Share> Shares { get; set; }
    }
    public enum PostCategory { Food, Business, Fitness, Fashion, Travel, Technology, News, Personal }
}