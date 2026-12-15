namespace Game.Global.Chat;

public class ChatDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ChatDialogModel chatDialogModel; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18
		public InputHandlersManager inputHandlers; //Field offset: 0x20
		public IInputHandler inputUpdater; //Field offset: 0x28
		public IDisposableContent<ChatDialogView> chatContent; //Field offset: 0x30
		public IDisposableContent<WhitespacesTrimInputValidator> validatorContent; //Field offset: 0x38

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10

	public ChatDialogUpdater(GlobalModel globalModel, ChatDialogModel chatDialogModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlers, InputActions inputActions, RectTransform parent, IRoomConnections roomConnections, IRegisterDisposable disposable) { }

	private void RegisterTab(ChatTab tab, TabView<Unit> tabView, ClickableItemsModel<ChatTab> chatTabs, List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> tabViews, IText chatTitle) { }

	public override void Update() { }

}

