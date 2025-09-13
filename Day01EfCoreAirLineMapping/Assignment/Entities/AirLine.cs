using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Entities
{
    [Table("Airlines")]
    class AirLine
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [MaxLength(100)]
        [MinLength(20)]
        public string Address { get; set; }
        public int Cont_Person { get; set; }


    }
}
