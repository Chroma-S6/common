namespace Common;

public record BaseResponse(FailureType? FailureType, IEnumerable<string>? FailureReasons)
{
    public BaseResponse() : this(null, (IEnumerable<string>?)null)
    {

    }
    public BaseResponse(FailureType? failureType, string? failureReason) : this(failureType, [failureReason!])
    {

    }
};