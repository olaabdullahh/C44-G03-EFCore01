using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Entities
{
    [Table("Routes")]
    class Route
    {
        [Key]
        public int Id { get; set; }

        [Column (TypeName = "Decimal(10,2)")]
        public decimal Destance { get; set; }

        [MaxLength(50)]
        public string? Destination { get; set; }

        public string? Origin { get; set; }

        [MaxLength(30)]
        public string? Classification { get; set; }

    }
}
