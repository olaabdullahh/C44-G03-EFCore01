using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Models
{
    class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FName { get; set; }
        public string? LName { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public int Dep_Id   { get; set; }

    }
}
