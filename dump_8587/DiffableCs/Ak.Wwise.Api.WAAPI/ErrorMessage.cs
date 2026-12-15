//Type is in global namespace

public class ErrorMessage : JsonSerializable
{
	public string message; //Field offset: 0x10
	public ErrorDetails details; //Field offset: 0x18

	public ErrorMessage() { }

}

