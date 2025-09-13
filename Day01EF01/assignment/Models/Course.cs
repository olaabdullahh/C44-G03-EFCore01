using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Models
{
    class Course
    {
        [Key]

        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public int Top_Id { get; set; }
            
    }
}
