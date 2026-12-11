using backend_asp_template.Helpers.Constants;

namespace backend_asp_template.Helpers.Utils
{
    public class ValidationErrorResponse
    {
        public string Field { get; set; } = string.Empty;
        public List<string> Messages { get; set; } = default!;
    }

    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;

        public static ApiResponse<T> SuccessResponse(int code, string message, T data)
        {
            return new ApiResponse<T>
            {
                Status = true,
                Code = code,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> FailureResponse(int code = CoreConstant.RESPONSE_INTERNAL_ERROR, string message = "Internal Server Error")
        {
            return new ApiResponse<T>
            {
                Status = false,
                Code = code,
                Message = message,
                Data = default!
            };
        }

        public static ApiResponse<T> ValidationResponse(T validationError, int code = CoreConstant.RESPONSE_ERROR, string message = "Enter data properly")
        {
            return new ApiResponse<T>
            {
                Status = false,
                Code = code,
                Message = message,
                Data = validationError
            };
        }
    }
}
