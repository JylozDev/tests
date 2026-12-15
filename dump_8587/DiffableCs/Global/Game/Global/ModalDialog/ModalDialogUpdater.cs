namespace Game.Global.ModalDialog;

public class ModalDialogUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public ModalRadioGroupModel <modalRadioGroupModel>5__2; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal void <Init>b__1(int value) { }

		internal int <Init>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_1
	{
		public CodexLoader loader; //Field offset: 0x10
		public IDisposableContent<CodexPageView> modalHintContent; //Field offset: 0x18

		public <>c__DisplayClass9_1() { }

		internal void <Init>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly List<IUpdater> _inputUpdaters; //Field offset: 0x28
	private ModalDialogData _model; //Field offset: 0x30
	private ModalDialogModel _modalDialogModel; //Field offset: 0x38
	private GlobalModel _globalModel; //Field offset: 0x40
	private InputHandlersManager _inputHandlersManager; //Field offset: 0x48
	private IInputHandler _inputHandler; //Field offset: 0x50
	private IDisposable _disposableContent; //Field offset: 0x58
	private ModalDialogComponentFactory _modalDialogComponentFactory; //Field offset: 0x60

	public ModalDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalDialogUpdater Init(ModalDialogModel modalDialogModel, GlobalScreenContent globalScreenContent, GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, Transform canvasParent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private static void SetText(LocalizedString modelLocalizedString, LocalizeStringEvent viewLocalizedStringEvent) { }

}

