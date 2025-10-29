using Domain.Enums;

namespace Domain.Models.State;

public class ResultState<T>
{
    public bool Succeeded { get; protected init; }
    public T Data { get; protected init; } = default!;
    public string PublicMessage { get; protected init; } = string.Empty;
    public ResultErrorType ErrorType { get; protected init; }

    public static ResultState<T> Success(T data)
    {
        return new ResultState<T> { Succeeded = true, Data = data, ErrorType = ResultErrorType.None };
    }

    public static ResultState<T> Failed(ResultErrorType errorType, string? publicMessage)
    {
        return new ResultState<T> { Succeeded = false, Data = default(T)!, ErrorType = errorType, PublicMessage = publicMessage ?? string.Empty };
    }
    
    public static ResultState<object> FailedWithNullData(ResultErrorType errorType, string? publicMessage)
    {
        return new ResultState<object> { Succeeded = false, Data = null!, ErrorType = errorType, PublicMessage = publicMessage ?? string.Empty };
    }

    public static ResultState<T> Failed(T data, ResultErrorType errorType, string? publicMessage)
    {
        return new ResultState<T> { Succeeded = false, Data = data, ErrorType = errorType, PublicMessage = publicMessage ?? string.Empty };
    }
}