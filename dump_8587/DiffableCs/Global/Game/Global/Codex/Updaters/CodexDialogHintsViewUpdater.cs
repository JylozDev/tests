namespace Game.Global.Codex.Updaters;

public class CodexDialogHintsViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<TabView`1<CodexTabs>> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__10_0(TabView<CodexTabs> t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public CodexDialogHintsViewUpdater <>4__this; //Field offset: 0x10
		public ClickableItemsModel<CodexDescription> clickableItemsModel; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly CodexDialogModel _codexDialogModel; //Field offset: 0x10
	private readonly ClientCodexModel _codexModel; //Field offset: 0x18
	private readonly CodexViewDescriptions _descriptions; //Field offset: 0x20
	private readonly IComponentInstantiateContent<CodexPageElementView> _codexPageElementTemplate; //Field offset: 0x28
	private readonly CodexDialogView _view; //Field offset: 0x30
	private readonly CodexLoader _loader; //Field offset: 0x38
	private readonly TabView<CodexTabs> _hintsButton; //Field offset: 0x40
	private readonly Dictionary<CodexDescription, IDisposableContent`1<CodexPageElementView>> _contents; //Field offset: 0x48
	private CodexDescription _selectedPage; //Field offset: 0x50
	private Nullable<CodexTabs> _currentTab; //Field offset: 0x58

	public CodexDialogHintsViewUpdater(GlobalModel globalModel, ClickableItemsModel<CodexDescription> clickableItemsModel, CodexViewDescriptions descriptions, IComponentInstantiateContent<CodexPageElementView> codexPageElementTemplate, CodexDialogView view, IRegisterDisposable registerDisposable) { }

	private void FillLabels(ClickableItemsModel<CodexDescription> clickableItemsModel) { }

	private bool IsAllViewed() { }

	private void SelectCurrentPage() { }

	public override void Update() { }

}

