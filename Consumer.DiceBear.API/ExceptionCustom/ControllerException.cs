using System.Net;

namespace Consumer.DiceBear.API.ExceptionCustom;

[Serializable]
public class ControllerException : Exception
{
    public HttpStatusCode status { get; }

    public ControllerException()
    {
    }

    public ControllerException(string message, HttpStatusCode status)
        : base(message)
    {
        this.status = status;
    }

    public ControllerException(string message)
        : base(message)
    {
    }

    public ControllerException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}