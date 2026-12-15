namespace Models.Messages.Chat;

public class SendMessageInCopsChatMessage : SendMessageInChatMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendMessageInCopsChatMessage(string message) { }

	public SendMessageInCopsChatMessage() { }

	public virtual string get_Type() { }

}

