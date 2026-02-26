using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceBAL.Responses
{
    public class BaseResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public BaseResponse(bool status, string message, T data)
        {
            Status = status;
            Message = message;
            Data = data;
        }

        // Static Helper Methods
        public static BaseResponse<T> Success(T data, string message = "Operation Successful")
        {
            return new BaseResponse<T>(true, message, data);
        }
        public static BaseResponse<T> Failure(string message, T data = default)
        {
            return new BaseResponse<T>(false, message, data);
        }
    }
}
