using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using static LibraryMS_API.Common.Enum.EnumRequestStatus;
namespace LibraryMS_API.Common.Filter
{
    public class ValidateModelFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                var errorResponse = new ResultModel
                {
                    Code = (int)RequestStatus.ValidationFailed,
                    Message = "Validation failed.",
                    Errors = errors
                };

                context.Result = new JsonResult(errorResponse)
                {
                    StatusCode = (int)RequestStatus.ValidationFailed
                };
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
