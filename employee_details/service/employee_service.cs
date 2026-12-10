using employee_details.Interface;
using employee_details.model;
using Microsoft.Data.SqlClient;

namespace employee_details.service
{
    public class employee_service : Iemployee
    {
        private readonly IConfiguration configuration;

        public employee_service(IConfiguration confi)
        {
            configuration = confi;

        }
        //insert

        public async Task<response_dto> employee_insert(Employee_model emp)
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("Dbconn")))
            {
                conn.Open();
                var query = "insert into details(name,email,password,phoneno)values(@name,@email,@password,@phoneno)";
                SqlCommand cmd = new SqlCommand(query,conn);
                cmd.Parameters.AddWithValue("@name", emp.name);
                cmd.Parameters.AddWithValue("@email", emp.email);
                cmd.Parameters.AddWithValue("@password",emp.password);
                cmd.Parameters.AddWithValue("@phoneno",emp.phoneno);

                cmd.ExecuteNonQuery();
            }
            return new response_dto("successfully upload",true);
        }

        //getall

        public async Task<response_dto> employee_getall()
        {
            List<Employee_model> list = new List<Employee_model>();
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("Dbconn")))
            {
                conn.Open();
                var query = "select * from details";
                SqlCommand cmd = new SqlCommand(query,conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee_model model = new Employee_model()
                    {
                        id = Convert.ToInt32(reader["id"]),
                        name = reader["name"].ToString(),
                        email = reader["email"].ToString(),
                        password = reader["password"].ToString(),
                        phoneno = Convert.ToInt64(reader["phoneno"])



                    };
                    list.Add(model);


                }
            }
            return new response_dto(list);
        }

        //getbyid

        public async Task<response_dto> employee_getbyid(int id)
        {
            List<Employee_model> List = new List<Employee_model>();
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("Dbconn")))
            {
                conn.Open();
                var query = "select * from details where id=@id";
                SqlCommand cmd = new SqlCommand(query,conn);
                cmd.Parameters.AddWithValue("@id",id);
                SqlDataReader reader= cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee_model employee = new Employee_model()
                    {
                        id = Convert.ToInt32(reader["id"]),
                        name = reader["name"].ToString(),
                        email = reader["email"].ToString(),
                        password = reader["password"].ToString(),
                        phoneno = Convert.ToInt64(reader["Phoneno"])
                    };
                    List.Add(employee);
                
                }
                return new response_dto(List);

            }
        }

        //update
        public async Task<response_dto> employee_update(Employee_model emp, int id)
        {

            using (SqlConnection conn=new SqlConnection(configuration.GetConnectionString("Dbconn")))
            {

                conn.Open();
                var query = "update details set name=@name,email=@email,password=@password,phoneno=@phoneno";
                SqlCommand cmd = new SqlCommand(query,conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name",emp.name);
                cmd.Parameters.AddWithValue("@email", emp.email);
                cmd.Parameters.AddWithValue("@password", emp.password);
                cmd.Parameters.AddWithValue("@phoneno",emp.phoneno);

                cmd.ExecuteNonQuery();



            }
            return new response_dto("Employee data updated successfully",true);
        }

        //delete
        public async Task<response_dto> employee_delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("Dbconn")))
            {

                conn.Open();
                var query = "Delete from details where id=@id";
                SqlCommand cmd = new SqlCommand(query,conn);
                cmd.Parameters.AddWithValue("id",id);
                cmd.ExecuteNonQuery();
            }
            return new response_dto("Employee data deleted successfully", true);
        }
    }
}
