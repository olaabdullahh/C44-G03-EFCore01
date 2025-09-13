using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Entities
{
    [Table("TransactionsName")]
    class Transaction
    {
     
        [Key]
        public int Id { get; set; }
      
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public DateOnly? DateOnly { get; set; }
        public int Al_Id { get; set; }
    }
}
