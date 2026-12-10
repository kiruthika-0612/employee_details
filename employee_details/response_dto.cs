using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace employee_details
{
    public class response_dto
    {
        public object data { get; set; }
        public string message{ get; set; }

        public bool status { get; set; }

        public response_dto(object data_) 
        {
            data = data_;
            
              
        }
        public response_dto(string message_,bool status_)
        {
            message = message_;
            status = status_;
        }

        
    }
}
