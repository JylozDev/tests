namespace System.Data.Common;

public abstract class DbException : ExternalException
{

	protected DbException() { }

	protected DbException(string message) { }

	protected DbException(SerializationInfo info, StreamingContext context) { }

}

