using EmployeeManagement.Entities.Modles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Data.Repository.Interface
{
    public interface IEmployeeRepo
    {
        IQueryable<Employee> Query();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task DeleteAsync(Employee employee);
        Task SaveAsync();

    }
}
