namespace UMX3rdParty.UnityMeshSimplifier;

public sealed class ValidateSimplificationOptionsException : Exception
{
	private readonly string propertyName; //Field offset: 0x90

	public virtual string Message
	{
		 get { } //Length: 106
	}

	public string PropertyName
	{
		 get { } //Length: 8
	}

	public ValidateSimplificationOptionsException(string propertyName, string message) { }

	public ValidateSimplificationOptionsException(string propertyName, string message, Exception innerException) { }

	public virtual string get_Message() { }

	public string get_PropertyName() { }

}

