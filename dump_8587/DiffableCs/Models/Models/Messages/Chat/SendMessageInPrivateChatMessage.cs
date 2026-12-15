namespace Models.Messages.Chat;

public class SendMessageInPrivateChatMessage : SendMessageInChatMessage
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x28

	public long PublicId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendMessageInPrivateChatMessage(long publicId, string message) { }

	public SendMessageInPrivateChatMessage() { }

	private void AddProperties() { }

	public long get_PublicId() { }

	public virtual string get_Type() { }

}

