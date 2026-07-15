using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class RefreshHashTokenEntity : BaseEntity
    {
        public required string HashToken { get; set; }
        public required DateTime Expires { get; set; }
        public required DateTime Created { get; set; }
        [ForeignKey(nameof(IdUser))]
        public required Guid IdUser { get; set; }
    }
}
