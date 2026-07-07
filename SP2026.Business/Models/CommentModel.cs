using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SP2026.Business.Models
{
    public class CommentModel
    {
        public Guid Id { get; set; }
      
        public string Description { get; set; }
    
        public DateOnly Date { get; set; }
        public Guid IdUser { get; set; }
        public Guid IdTip { get; set; }
    }
}
