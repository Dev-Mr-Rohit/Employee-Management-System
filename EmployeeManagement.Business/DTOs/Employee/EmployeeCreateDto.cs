using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Business.DTOs.Employee
{
    public class EmployeeCreateDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public int Salary { get; set; }

        public int DepartmentId { get; set; }

    }
}
