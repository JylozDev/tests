namespace Game.Global.Codex.Updaters;

public class CodexDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public CodexInputHandler inputActionUpdater; //Field offset: 0x20
		public CodexDialogModel model; //Field offset: 0x28

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public IDisposableContent<CodexDialogView> touchViewDisposable; //Field offset: 0x10
		public IDisposableContent<CodexDialogView> keyboardViewDisposable; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__1() { }

		internal void <.ctor>b__2() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10

	public CodexDialogUpdater(GlobalModel globalModel, IBuffAdapter buffAdapter, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, IRoomConnection roomConnection, InputActions inputActions, Transform parent, IRegisterDisposable disposable) { }

	public override void Update() { }

}

