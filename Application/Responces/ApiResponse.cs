using System.Net;

namespace Application.Responses;

public class ApiResponse<T>
{
    public HttpStatusCode StatusCode { get; set; }
    public bool Success => (int)StatusCode >= 200 && (int)StatusCode < 300;
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = [];

    public ApiResponse(HttpStatusCode statusCode, string message, T? data)
    {
        StatusCode = statusCode;
        Message = message;
        Data = data;
    }
    public ApiResponse(HttpStatusCode statusCode, string message)
    {
        StatusCode = statusCode;
        Message = message;
    }

    public static ApiResponse<T> SuccessResponse(T data, string message, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new(statusCode, message, data);

    public static ApiResponse<T> FailureResponse(string message, HttpStatusCode statusCode, IEnumerable<string>? errors = null)
    {
        var response = new ApiResponse<T>(statusCode, message);
        response.Errors = errors?.ToList() ?? [message];
        return response;
    }
}