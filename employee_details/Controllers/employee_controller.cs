using employee_details.Interface;
using employee_details.model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace employee_details.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class employee_controller : ControllerBase
    {

        private readonly Iemployee employee;
        private object details;
        private object id;

        public employee_controller(Iemployee emp)
        {
            employee = emp;
        }
        //insert
        [HttpPost("employee_insert")]
        public async Task<response_dto> employee_insert(Employee_model emp)
        {
            return await employee.employee_insert(emp);
        }
        //getall
        [HttpGet("employee_getall")]
        public async Task<response_dto> employee_getall()
        {
            return await employee.employee_getall();
        }

        //getbyid
        [HttpGet("employee_getbyid")]
        public async Task<response_dto> employee_getbyid(int id)
        {
            return await employee.employee_getbyid(id);
        }

        //update
        [HttpPut("employee_update")]
        public async Task<response_dto> employee_update(Employee_model emp,int id)
        {
            return await employee.employee_update(emp,id);

        }

        //delete
        [HttpDelete("employee_delete")]
        public async Task<response_dto> employee_delete(int id)
        {
            return await employee.employee_delete(id);
        }

    }
}
