namespace Models.Messages.Chat;

public class SendMessageInLocationChatMessage : SendMessageInChatMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendMessageInLocationChatMessage(string message) { }

	public SendMessageInLocationChatMessage() { }

	public virtual string get_Type() { }

}

