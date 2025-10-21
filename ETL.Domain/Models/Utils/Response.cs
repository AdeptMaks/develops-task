namespace ETL.Domain.Models.Utils;

public class Response<T>
{
    public T? Value { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsSuccess => ErrorMessage == null;
    public bool IsFailure => !IsSuccess;    
    public Response(T Value)
    {
        this.Value = Value;
    }
    public Response(string ErrorMessage)
    {
        this.ErrorMessage = ErrorMessage;
    }
}
