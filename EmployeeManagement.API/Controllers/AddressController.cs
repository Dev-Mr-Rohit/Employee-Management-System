using EmployeeManagement.Data.Dbcontex;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly EmployeeDbcontex _dbcontex;

        public AddressController(EmployeeDbcontex dbcontex)
        {
            _dbcontex = dbcontex;
        }

    }
}
