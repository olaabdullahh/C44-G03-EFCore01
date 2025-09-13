using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Entities
{
    [Table("EmployeesName")]
    class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [MaxLength(100)]
        [MinLength(20)]
        public string Address { get; set; }

        [MaxLength(20)]
        public string? Position { get; set; }
        public char Gender { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public int Al_Id { get; set; }

    }
}
