namespace Models.Messages.Chat;

public class SendMessageInRealmChatMessage : SendMessageInChatMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendMessageInRealmChatMessage(string message) { }

	public SendMessageInRealmChatMessage() { }

	public virtual string get_Type() { }

}

