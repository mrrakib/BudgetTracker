using System.Net;

namespace BudgetTracker.Shared.Models;

public class CommonResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static CommonResponse<T> SuccessResponse(T data, string message = "Operation successful", int statusCode = (int)HttpStatusCode.OK)
    {
        return new CommonResponse<T>
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Data = data
        };
    }

    public static CommonResponse<T> CreatedResponse(T data, string message = "Resource created successfully")
    {
        return new CommonResponse<T>
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.Created,
            Message = message,
            Data = data
        };
    }

    public static CommonResponse<T> FailResponse(string message, int statusCode = (int)HttpStatusCode.BadRequest, List<string>? errors = null)
    {
        return new CommonResponse<T>
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Errors = errors
        };
    }

    public static CommonResponse<T> NotFoundResponse(string message = "Resource not found")
    {
        return new CommonResponse<T>
        {
            Success = false,
            StatusCode = (int)HttpStatusCode.NotFound,
            Message = message
        };
    }

    public static CommonResponse<T> UnauthorizedResponse(string message = "Unauthorized")
    {
        return new CommonResponse<T>
        {
            Success = false,
            StatusCode = (int)HttpStatusCode.Unauthorized,
            Message = message
        };
    }

    public static CommonResponse<T> ServerErrorResponse(string message = "An unexpected error occurred")
    {
        return new CommonResponse<T>
        {
            Success = false,
            StatusCode = (int)HttpStatusCode.InternalServerError,
            Message = message
        };
    }
}
