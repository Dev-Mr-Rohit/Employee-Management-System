using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Entities.Modles;

namespace EmployeeManagement.Data.Dbcontex
{
    public class EmployeeDbcontex : DbContext
    {
        public EmployeeDbcontex(DbContextOptions<EmployeeDbcontex> options) : base(options)
        {
        }


       public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Address> Addresss { get; set; }

       
    }

  
}
