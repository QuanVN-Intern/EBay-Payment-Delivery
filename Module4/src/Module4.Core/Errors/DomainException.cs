namespace Module4.Core.Errors;

public class DomainException : Exception
{
    public ErrorCode Code { get; }

    public DomainException(ErrorCode code, string message)
        : base(message)
    {
        Code = code;
    }
}
