using employee_details.model;

namespace employee_details.Interface
{
    public interface Iemployee
    {
        Task<response_dto> employee_delete(int id);
        Task<response_dto> employee_getall();
        Task<response_dto> employee_getbyid(int id);
        Task<response_dto> employee_insert(Employee_model emp);
        Task<response_dto> employee_update(Employee_model emp, int id);
    }
}
