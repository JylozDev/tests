namespace System;

public class TypeAccessException : TypeLoadException
{

	public TypeAccessException() { }

	public TypeAccessException(string message) { }

	protected TypeAccessException(SerializationInfo info, StreamingContext context) { }

}

