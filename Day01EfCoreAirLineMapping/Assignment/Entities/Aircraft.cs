using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Entities
{

    [Table("AircraftsName")]
    class Aircraft
    {

       

        [Key]
        public int Id { get; set; }
        public int Capacity { get; set; }
        public string Model { get; set; }
        public string Maj_Pilot { get; set; }
        public string AssistantName { get; set; }
        public string Host01 { get; set; }
        public string Host02 { get; set; }
        public int Al_Id { get; set; }

    }
}
