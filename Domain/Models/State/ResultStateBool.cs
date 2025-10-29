using Domain.Enums;

namespace Domain.Models.State;

public class ResultStateBool : ResultState<bool>
{
    public static ResultStateBool Success()
    {
        return new ResultStateBool { Succeeded = true, Data = true };
    }

    public static ResultStateBool Failed()
    {
        return new ResultStateBool { Succeeded = false, Data = false };
    }
    
    public static ResultStateBool Failed(ResultErrorType errorType, string? publicMessage)
    {
        return new ResultStateBool { Succeeded = false, Data = false, ErrorType = errorType, PublicMessage = publicMessage };
    }
}