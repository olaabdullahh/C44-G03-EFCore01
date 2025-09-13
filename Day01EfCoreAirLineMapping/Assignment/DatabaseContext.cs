using Assignment.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    class DatabaseContext :  DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = . ; Database = AirLineAssignment ; Trusted_Connection = True ; TrustServerCertificate = True");
        }
       public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<AirLine> AirLines { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes{ get; set; }

    }
}
