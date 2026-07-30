using EmployeeManagement.Business.DTOs.Employee;
using EmployeeManagement.Business.DTOs.Short;
using EmployeeManagement.Entities.Modles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Business.Services.Interface
{
 public interface IEmployeeService
    {
        Task CreateAsync(EmployeeCreateDto dto);
        Task<EmployeeGetDto?> GetByIdAsync(int id);
      
        Task<EmployeeGetDto?> UpdateAsync(int id, EmployeeUpdateDto dto);
        Task<List<EmployeeGetDto>> GetAllAsync(EmployeeQueryParams query);
        Task DeleteAsync(int id);
        
    }
}
