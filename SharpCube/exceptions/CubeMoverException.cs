namespace SharpCube.exceptions
{
    public class CubeMoverException : Exception
    {
        public CubeMoverException()
        {

        }

        public CubeMoverException(string message) : base(message)
        {

        }

        public CubeMoverException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }
}
