namespace Game.Global.Codex.Updaters;

public class CodexDialogBuffsViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public CodexDialogBuffsViewUpdater <>4__this; //Field offset: 0x10
		public ClickableItemsModel<CodexBuffsDescription> clickableItemsModel; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly CodexDialogModel _codexDialogModel; //Field offset: 0x10
	private readonly CodexBuffsViewDescriptions _descriptions; //Field offset: 0x18
	private readonly IComponentInstantiateContent<CodexBuffPageElementView> _codexPageElementTemplate; //Field offset: 0x20
	private readonly CodexDialogView _view; //Field offset: 0x28
	private readonly IBuffAdapter _buffAdapter; //Field offset: 0x30
	private readonly CodexLoader _loader; //Field offset: 0x38
	private readonly TabView<CodexTabs> _hintsButton; //Field offset: 0x40
	private readonly Dictionary<CodexBuffsDescription, IDisposableContent`1<CodexPageElementView>> _contents; //Field offset: 0x48
	private CodexBuffsDescription _selectedPage; //Field offset: 0x50
	private Nullable<CodexTabs> _currentTab; //Field offset: 0x58

	public CodexDialogBuffsViewUpdater(GlobalModel globalModel, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, CodexBuffsViewDescriptions descriptions, IComponentInstantiateContent<CodexBuffPageElementView> codexPageElementTemplate, CodexDialogView view, IBuffAdapter buffAdapter, IRegisterDisposable registerDisposable) { }

	private void FillLabels(ClickableItemsModel<CodexBuffsDescription> clickableItemsModel) { }

	private IText GetDescription(CodexBuffsDescription selectedPage, CodexBuffsViewDescription viewDescription) { }

	private void SelectCurrentPage() { }

	public override void Update() { }

}

