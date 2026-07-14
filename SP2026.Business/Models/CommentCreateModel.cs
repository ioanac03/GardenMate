using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SP2026.Business.Models
{
    public class CommentCreateModel
    {
        public required string Description { get; set; }
    }
}
