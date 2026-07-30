using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Entities.Modles
{
    public class EmployeeAddress
    {
       
            public int EmployeeId { get; set; }
            public Employee Employee { get; set; }

            public int AddressId { get; set; }
            public Address Address { get; set; }
        
    }
}
