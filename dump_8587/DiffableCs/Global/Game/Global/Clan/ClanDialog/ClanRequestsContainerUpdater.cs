namespace Game.Global.Clan.ClanDialog;

public class ClanRequestsContainerUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly ISetNow _now; //Field offset: 0x20
	private readonly ClickableItemsModel<Int32> _requestAcceptsClickableModel; //Field offset: 0x28
	private readonly ClickableItemsModel<Int32> _requestDeclinesClickableModel; //Field offset: 0x30
	private readonly ClanRequestsContainerView _view; //Field offset: 0x38
	private readonly IComponentInstantiateContent<ClanRequestLineView> _clanRequestLineContent; //Field offset: 0x40
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x48
	private readonly Dictionary<Int32, IDisposableContent`1<ClanRequestLineView>> _views; //Field offset: 0x50
	private readonly HashSet<Int32> _activeRequestIndexes; //Field offset: 0x58
	private readonly List<Int32> _notActiveRequestIndexes; //Field offset: 0x60

	public ClanRequestsContainerUpdater(ClanModel clanModel, ClanDialogModel dialogModel, ISetNow now, ClickableItemsModel<Int32> requestAcceptsClickableModel, ClickableItemsModel<Int32> requestDeclinesClickableModel, ClanRequestsContainerView view, IComponentInstantiateContent<ClanRequestLineView> clanRequestLineContent, ClanLocalization clanLocalization, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	public override void Update() { }

}

