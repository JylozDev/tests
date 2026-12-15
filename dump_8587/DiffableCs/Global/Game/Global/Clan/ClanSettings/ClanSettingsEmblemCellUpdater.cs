namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsEmblemCellUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public ClickableItemsModel<Int32> emblemClickableItemsModel; //Field offset: 0x10
		public int index; //Field offset: 0x18
		public IDisposableContent<ClanCellEmblemView> disposableContent; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly int _index; //Field offset: 0x18
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x20
	private readonly int _emblemsPerPage; //Field offset: 0x28
	private readonly ClanCellEmblemView _view; //Field offset: 0x30
	private int _currentPage; //Field offset: 0x38

	public ClanSettingsEmblemCellUpdater(ClanSettingsDialogModel dialogModel, Transform emblemsContent, int index, ClanEmblemViewDescriptions clanEmblemViewDescriptions, IComponentInstantiateContent<ClanCellEmblemView> clanCellEmblemView, int emblemsPerPage, ClickableItemsModel<Int32> emblemClickableItemsModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

	private void UpdateEmblem(int emblemIndex) { }

}

