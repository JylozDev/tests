namespace Game.Global.Chat;

public class ChatSelectedTabViewUpdater : IUpdater
{
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x10
	private readonly EnumStateElement<ChatScreen> _stateScreen; //Field offset: 0x18
	private readonly List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> _tabViews; //Field offset: 0x20
	private readonly ChatDialogView _view; //Field offset: 0x28

	public ChatSelectedTabViewUpdater(ChatDialogModel chatDialog, ChatDialogView view, List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> tabViews) { }

	public override void Update() { }

}

