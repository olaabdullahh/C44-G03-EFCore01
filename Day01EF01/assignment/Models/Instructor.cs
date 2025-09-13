using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Models
{
    class Instructor
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Address { get; set; }
        public int Bouns { get; set; }
        public int Salary { get; set; }
        public int HourRate { get; set; }

        public int Dept_Id { get; set; }
    }
}
