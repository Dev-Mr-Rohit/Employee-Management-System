using AutoMapper;
using EmployeeManagement.Business.DTOs.Employee;
using EmployeeManagement.Business.DTOs.Short;
using EmployeeManagement.Business.Exceptions;
using EmployeeManagement.Business.Services.Interface;
using EmployeeManagement.Data.Repository.Interface;
using EmployeeManagement.Entities.Modles;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;



namespace EmployeeManagement.Business.Services.Implimentation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper)
        {
            _employeeRepo = employeeRepo;
            _mapper = mapper;
        }

        public async Task CreateAsync(EmployeeCreateDto dto)
        {
            var emp= _mapper.Map<Employee>(dto);
          await _employeeRepo.AddAsync(emp);
            await _employeeRepo.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);

            if (emp == null)
                return;
            await _employeeRepo.DeleteAsync(emp);
            await _employeeRepo.SaveAsync();

        }

        public async Task<EmployeeGetDto?> GetByIdAsync(int id)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);

            if (emp == null)
                throw new NotFoundException($"Employee with id {id} not found");
            return _mapper.Map<EmployeeGetDto>(emp);
        }

        public async Task<EmployeeGetDto?> UpdateAsync(int id, EmployeeUpdateDto dto)
        {
            var emp= await _employeeRepo.GetByIdAsync(id);

            if (emp == null)
                return null;
           _mapper.Map(dto,emp);

            await _employeeRepo.SaveAsync();
            return _mapper.Map<EmployeeGetDto?>(emp);
            
        }

        public async Task<List<EmployeeGetDto>> GetAllAsync(EmployeeQueryParams query)
        {
            var employees = _employeeRepo.Query();

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim().ToLower();

                employees = employees.Where(e =>
                    e.Name.ToLower().Contains(search) ||
                    e.Email.ToLower().Contains(search));
            }

            // Pagination
            employees = employees
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize);

            var result = await employees.ToListAsync();

            return _mapper.Map<List<EmployeeGetDto>>(result);
        }
    }
}