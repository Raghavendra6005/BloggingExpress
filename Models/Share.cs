using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BlogDemo.Models
{
    public class Share
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public string UserId { get; set; }
        public virtual Post Post { get; set; }
        public virtual ApplicationUser User { get; set; }
        public DateTime SharedAt { get; set; } = DateTime.Now;
    }
}