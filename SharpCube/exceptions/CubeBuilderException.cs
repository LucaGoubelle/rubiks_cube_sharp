namespace SharpCube.exceptions;


[Serializable]
public class CubeBuilderException : Exception
{
    public CubeBuilderException()
    {
        
    }

    public CubeBuilderException(string message) : base(message)
    {
        
    }

    public CubeBuilderException (string message, Exception innerException)
        : base (message, innerException)
    {}  
}
