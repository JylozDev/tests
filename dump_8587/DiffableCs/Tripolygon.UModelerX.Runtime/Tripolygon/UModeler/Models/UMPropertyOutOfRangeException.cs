namespace Tripolygon.UModeler.Models;

public class UMPropertyOutOfRangeException : UMPropertyException, ISerializable
{
	private static string rangeMessage; //Field offset: 0x0
	private object actualValue; //Field offset: 0x98

	public override object ActualValue
	{
		 get { } //Length: 8
	}

	public virtual string Message
	{
		 get { } //Length: 284
	}

	private static string RangeMessage
	{
		private get { } //Length: 88
	}

	public UMPropertyOutOfRangeException() { }

	public UMPropertyOutOfRangeException(string propertyName) { }

	public UMPropertyOutOfRangeException(string propertyName, string message) { }

	public UMPropertyOutOfRangeException(string message, Exception innerException) { }

	public UMPropertyOutOfRangeException(string propertyName, object actualValue, string message) { }

	protected UMPropertyOutOfRangeException(SerializationInfo info, StreamingContext context) { }

	public override object get_ActualValue() { }

	public virtual string get_Message() { }

	private static string get_RangeMessage() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

