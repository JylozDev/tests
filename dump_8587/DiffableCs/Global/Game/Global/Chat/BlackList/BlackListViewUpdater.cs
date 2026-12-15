namespace Game.Global.Chat.BlackList;

public class BlackListViewUpdater : IUpdater
{
	private readonly Int64[] _wasPublicIds; //Field offset: 0x10
	private readonly Int64[] _publicIds; //Field offset: 0x18
	private readonly IDisposableContent<BlackListItemView>[] _views; //Field offset: 0x20
	private readonly IComponentInstantiateContent<BlackListItemView> _template; //Field offset: 0x28
	private readonly BlackListDialogView _view; //Field offset: 0x30
	private readonly BlackListModel _blackListModel; //Field offset: 0x38
	private readonly ClickableItemsModel<Int64> _clickablePublicIds; //Field offset: 0x40
	private int _wasCount; //Field offset: 0x48

	public BlackListViewUpdater(IComponentInstantiateContent<BlackListItemView> template, BlackListDialogView view, BlackListModel blackListModel, ClickableItemsModel<Int64> clickablePublicIds, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private void RefreshCount(int count) { }

	private void RefreshPublicIds(out int count) { }

	private void RefreshValues(int count) { }

	public override void Update() { }

}

