using EmployeeManagement.Data.Dbcontex;
using EmployeeManagement.Data.Repository.Interface;
using EmployeeManagement.Entities.Modles;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Data.Repository.Implimentasion
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly EmployeeDbcontex _dbcontext;
        public EmployeeRepo(EmployeeDbcontex dbcontex)
        {
            _dbcontext = dbcontex;
        }

        public async Task AddAsync(Employee employee)
        {
           await _dbcontext.Employees.AddAsync(employee);
        }

        public async Task DeleteAsync(Employee employee)
        {
           _dbcontext.Employees.Remove(employee);
        }

        public  Task<Employee?> GetByIdAsync(int id)
        {
            return _dbcontext.Employees
        .Include(e => e.Department)
        .Include(e => e.Addresses)
        .FirstOrDefaultAsync(x => x.Id == id);
        }

        public  IQueryable<Employee> Query() => _dbcontext.Employees.AsQueryable().Include(e=>e.Department).Include(e=>e.Addresses);


        public async Task SaveAsync()
        {
           await _dbcontext.SaveChangesAsync();
        }
    }
}
