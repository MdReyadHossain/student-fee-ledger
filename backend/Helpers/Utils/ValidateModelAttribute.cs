using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace backend_asp_template.Helpers.Utils
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToList()
                    );

                var validationErrors = errors.Select(kvp => new ValidationErrorResponse
                {
                    Field = kvp.Key,
                    Messages = kvp.Value ?? ["Invalid input"]
                }).ToList();

                var response = ApiResponse<object>.ValidationResponse(validationErrors);
                context.Result = new BadRequestObjectResult(response);
            }
        }
    }
}
