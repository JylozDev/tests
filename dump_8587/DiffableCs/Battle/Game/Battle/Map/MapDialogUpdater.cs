namespace Game.Battle.Map;

internal class MapDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18
		public InputHandlersManager inputHandlersManager; //Field offset: 0x20
		public MapDialogModel mapDialogModel; //Field offset: 0x28
		public IDisposable disposableContent; //Field offset: 0x30
		public IInputHandler handler; //Field offset: 0x38
		public UniversalRenderPipelineAsset asset; //Field offset: 0x40
		public bool oldHDR; //Field offset: 0x48

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly CompositeUpdater _updaters; //Field offset: 0x10

	public MapDialogUpdater(InputHandlersManager inputHandlersManager, DeviceModel deviceModel, IRegisterDisposable disposable, BattleModel battleModel, BattleScreenContent battleScreenContent, Transform canvasParent, InputActions inputActions, GlobalModel globalModel, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, UpdaterPool updaterPool) { }

	public override void Update() { }

}

