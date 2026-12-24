using Microsoft.AspNetCore.Diagnostics;

namespace Clinic_Managment.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var result = exception is AppException appException
                       ? Results.Problem(appException.Message, httpContext.Request.Path, appException.StatusCode)
                       : Results.Problem(" Unexpected error occurred", httpContext.Request.Path, StatusCodes.Status500InternalServerError);
            await result.ExecuteAsync(httpContext);
            return true;

        }
    }
}
