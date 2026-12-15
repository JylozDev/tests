namespace Models.Messages.Chat;

public class SetChatFilterSettingsMessage : Message
{
	private readonly IPrimitiveData<PrivateChatFilterDescription> _privateChatFilter; //Field offset: 0x20

	public PrivateChatFilterDescription PrivateChatFilter
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetChatFilterSettingsMessage(PrivateChatFilterDescription privateChatFilterType) { }

	public SetChatFilterSettingsMessage() { }

	public PrivateChatFilterDescription get_PrivateChatFilter() { }

	public virtual string get_Type() { }

}

