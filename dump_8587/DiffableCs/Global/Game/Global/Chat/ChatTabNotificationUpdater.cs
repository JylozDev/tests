namespace Game.Global.Chat;

public class ChatTabNotificationUpdater : IUpdater
{
	private readonly ChatsModel _chatsModel; //Field offset: 0x10
	private readonly List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> _tabs; //Field offset: 0x18

	public ChatTabNotificationUpdater(ChatsModel chatsModel, List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> tabs) { }

	public override void Update() { }

}

