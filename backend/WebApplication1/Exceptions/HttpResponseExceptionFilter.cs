using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Exceptions
{
    public class HttpResponseExceptionFilter : IActionFilter, IOrderedFilter
    {
		public int Order => int.MaxValue - 10;

        public void OnActionExecuting(ActionExecutingContext context) { }

		public void OnActionExecuted(ActionExecutedContext context)
		{
			if (context.Exception is ResourceNotFoundException resourceNotFoundException)
			{
				context.Result = new NotFoundObjectResult(new ProblemDetails
				{
					Status = StatusCodes.Status404NotFound,
					Title = "Not found",
					Detail = resourceNotFoundException.Message
				});
				context.ExceptionHandled = true;
			}
			else if (context.Exception is BusinessValidationException businessValidationException)
			{
				context.Result = new BadRequestObjectResult(new ProblemDetails
				{
					Status = StatusCodes.Status400BadRequest,
					Title = "Bad request",
					Detail = businessValidationException.Message
				});
				context.ExceptionHandled = true;
			}
		}
	}
}
