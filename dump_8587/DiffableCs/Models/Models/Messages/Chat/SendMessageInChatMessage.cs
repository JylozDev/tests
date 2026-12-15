namespace Models.Messages.Chat;

public abstract class SendMessageInChatMessage : Message
{
	private readonly IPrimitiveData<String> _message; //Field offset: 0x20

	public string Message
	{
		 get { } //Length: 70
	}

	protected SendMessageInChatMessage(string message) { }

	protected SendMessageInChatMessage() { }

	public string get_Message() { }

}

