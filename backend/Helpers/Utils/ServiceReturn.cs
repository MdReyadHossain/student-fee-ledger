using backend.Helpers.Constants;

namespace backend.Helpers.Utils
{
    public class ServiceReturn<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; } = CoreConstant.RESPONSE_OK;
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;

        public static ServiceReturn<T> Ok(T data, string message = "Successfully found data", int statusCode = CoreConstant.RESPONSE_OK)
        {
            return new ServiceReturn<T>
            {
                Success = true,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        public static ServiceReturn<T> Fail(int statusCode, string message)
        {
            return new ServiceReturn<T>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Data = default!
            };
        }
    }
}
