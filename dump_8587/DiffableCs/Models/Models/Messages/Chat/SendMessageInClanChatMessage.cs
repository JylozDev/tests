namespace Models.Messages.Chat;

public class SendMessageInClanChatMessage : SendMessageInChatMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendMessageInClanChatMessage(string message) { }

	public SendMessageInClanChatMessage() { }

	public virtual string get_Type() { }

}

