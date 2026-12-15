namespace Game.Global.Chat;

public struct ChatMessagePair
{
	public ChatMessageModel Model; //Field offset: 0x0
	public IDisposableContent<ChatMessageView> View; //Field offset: 0x8

}

