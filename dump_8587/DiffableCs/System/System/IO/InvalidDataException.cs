namespace System.IO;

public sealed class InvalidDataException : SystemException
{

	public InvalidDataException() { }

	private InvalidDataException(SerializationInfo info, StreamingContext context) { }

}

