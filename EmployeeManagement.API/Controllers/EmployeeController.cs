using EmployeeManagement.Business.DTOs.Employee;
using EmployeeManagement.Business.DTOs.Short;
using EmployeeManagement.Business.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByid(int id)
        {
            var data = await _service.GetByIdAsync(id);

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateDto createDto)
        {
            await _service.CreateAsync(createDto);
            return Ok("Post your Data Successful");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Data Deleted");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,[FromBody] EmployeeUpdateDto updateDto)
        {
            var emp = await _service.UpdateAsync(id, updateDto);

            if (emp == null)
                return NotFound();

            return Ok(emp);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll( [FromQuery]EmployeeQueryParams query)
        {
            var data = await _service.GetAllAsync(query);
            return Ok(data);
        }

        
    }

}
