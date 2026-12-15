namespace Unova.Domain.Exceptions;

public class ForbiddenException : Exception
{
    public ForbiddenException() { }
    public ForbiddenException(string msg) : base(msg) { }
    public ForbiddenException(string msg, Exception ex) : base(msg, ex) { }
}
