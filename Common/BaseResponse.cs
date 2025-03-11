namespace Common;

public record BaseResponse(FailureType? FailureType, IEnumerable<string>? FailureReasons)
{
    public BaseResponse() : this(null, null)
    {

    }
};