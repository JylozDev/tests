namespace Game.Global.Chat;

public interface IChatMessageSource
{

	public List<ChatMessageModel> NewMessageAdded
	{
		 get { } //Length: 0
	}

	public bool ShouldRaiseNotification
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public List<ChatMessageModel> get_NewMessageAdded() { }

	public bool get_ShouldRaiseNotification() { }

}

