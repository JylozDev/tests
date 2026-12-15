namespace Models.Messages.Chat;

public class SendMessageInPartyChatMessage : SendMessageInChatMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendMessageInPartyChatMessage(string message) { }

	public SendMessageInPartyChatMessage() { }

	public virtual string get_Type() { }

}

