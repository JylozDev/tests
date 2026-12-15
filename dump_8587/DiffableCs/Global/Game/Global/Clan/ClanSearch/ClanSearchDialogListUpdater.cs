namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogListUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public ClanPreviewModel model; //Field offset: 0x10
		public ClanSearchDialogListUpdater <>4__this; //Field offset: 0x60

		public <>c__DisplayClass12_0() { }

		internal bool <UpdateSelections>b__0(UserClanRequestModel r) { }

	}

	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x18
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x20
	private readonly ClickableItemsModel<String> _clickableItemsModel; //Field offset: 0x28
	private readonly IComponentInstantiateContent<ClanSearchLineView> _searchLineContent; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"model", "content"})]
	private readonly List<ValueTuple`2<ClanPreviewModel, IDisposableContent`1<ClanSearchLineView>>> _lines; //Field offset: 0x48

	public ClanSearchDialogListUpdater(ClanModel clanModel, ClanSearchDialogView dialogView, ClanSearchDialogModel dialogModel, ClickableItemsModel<String> clickableItemsModel, IComponentInstantiateContent<ClanSearchLineView> searchLineContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, INow now) { }

	private void Clear() { }

	private void Redraw() { }

	public override void Update() { }

	private void UpdateSelections() { }

}

