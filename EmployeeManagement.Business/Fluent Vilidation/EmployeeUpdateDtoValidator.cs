using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Business.Fluent_Vilidation
{
    public class EmployeeUpdateDtoValidator:AbstractValidator<DTOs.Employee.EmployeeUpdateDto>
    {
        public EmployeeUpdateDtoValidator() 
        {
            RuleFor(x => x.Email)
             .EmailAddress()
             .When(x => x.Email != null);

            RuleFor(x => x.Salary)
                .GreaterThan(0)
                .When(x => x.Salary != null);
        }
    }
}
