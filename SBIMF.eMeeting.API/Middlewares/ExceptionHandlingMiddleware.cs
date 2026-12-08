using Newtonsoft.Json;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface.Exceptions;
using System.Net;
using System.Security.Claims;

namespace SBIMF.eMeeting.API.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            IServiceScopeFactory scopeFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _next = next;
            _scopeFactory = scopeFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var errorLogRepo = scope.ServiceProvider.GetRequiredService<IErrorLogRepository>();
                    await HandleExceptionAsync(context, ex, errorLogRepo);
                }
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, IErrorLogRepository errorLogRepository)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            //var userId = httpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //var userName = httpContext?.User.Identity?.Name;
            var userId = httpContext?.User.FindFirst("UserId")?.Value; 
            var userName = httpContext?.User.FindFirst("UserName")?.Value;
            var ip = httpContext?.Connection.RemoteIpAddress?.ToString();
            var path = httpContext?.Request.Path.ToString();
            var method = httpContext?.Request.Method;

            var statusCode = (int)HttpStatusCode.InternalServerError;
            var exceptionType = ex.GetType().Name;
            var severity = "Low";
            var source = "API";

            switch (ex)
            {
                case UnauthorizedAccessException:
                    statusCode = (int)HttpStatusCode.Unauthorized;
                    severity = "Medium";
                    source = "Authorization";
                    break;
                case KeyNotFoundException:
                    statusCode = (int)HttpStatusCode.NotFound;
                    severity = "Low";
                    source = "Repository";
                    break;
                case ArgumentNullException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    severity = "Low";
                    source = "BusinessLogic";
                    break;
                case InvalidOperationException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    severity = "Medium";
                    source = "BusinessLogic";
                    break;
                case Microsoft.Data.SqlClient.SqlException:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    severity = "Critical";
                    source = "Database";
                    break;
                default:
                    severity = "High";
                    source = "API";
                    break;
            }

            var inner = ex.InnerException?.ToString();
            var additionalData = JsonConvert.SerializeObject(new
            {
                Query = httpContext?.Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString()),
                Headers = httpContext?.Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString())
            });

            var log = new ErrorLogDto
            {
                // With this:
                UserId = Guid.TryParse(userId, out var guid) ? guid : (Guid?)null,
                UserName = userName,
                Path = path,
                HttpMethod = method,
                ErrorMessage = ex.Message,
                ExceptionType = exceptionType,
                StackTrace = ex.StackTrace,
                Severity = severity,
                Source = source,
                StatusCode = statusCode,
                IpAddress = ip,
                InnerException = inner,
                AdditionalData = additionalData
            };

            await errorLogRepository.AddAsync(log);


            // Prepare unified response model
            var apiResponse = new ApiResponse<object>
            {
                IsSuccess = false,
                Message = ex.Message,
                Data = new
                {
                    ExceptionType = exceptionType,
                    StatusCode = statusCode,
                    Severity = severity,
                    Source = source,
                    Path = path
                }
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            // Added IsSuccess and Message to frontend response
            //await context.Response.WriteAsync(JsonConvert.SerializeObject(new
            //{
                //IsSuccess = false,
                //Message = ex.Message,
                //error = ex.Message,
                //type = exceptionType,
                //severity,
                //statusCode
            //}));
            await context.Response.WriteAsync(JsonConvert.SerializeObject(apiResponse));
        }
    }
}
