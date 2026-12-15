namespace Tripolygon.UModeler.Models;

public class UMPropertyException : SystemException, ISerializable
{
	private string propertyName; //Field offset: 0x90

	public virtual string Message
	{
		 get { } //Length: 165
	}

	public override string ParamName
	{
		 get { } //Length: 8
	}

	public UMPropertyException() { }

	public UMPropertyException(string message) { }

	public UMPropertyException(string message, Exception innerException) { }

	public UMPropertyException(string message, string propertyName, Exception innerException) { }

	public UMPropertyException(string message, string propertyName) { }

	protected UMPropertyException(SerializationInfo info, StreamingContext context) { }

	public virtual string get_Message() { }

	public override string get_ParamName() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

