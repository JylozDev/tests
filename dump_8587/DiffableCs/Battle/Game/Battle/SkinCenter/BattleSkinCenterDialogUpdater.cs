namespace Game.Battle.SkinCenter;

public class BattleSkinCenterDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public INow now; //Field offset: 0x10
		public BattleModeDescription battleMode; //Field offset: 0x18
		public BattleModel battleModel; //Field offset: 0x20
		public BattleScreenContent battleScreenContent; //Field offset: 0x28
		public InputHandlersManager inputHandlersManager; //Field offset: 0x30
		public BattleCharacterModel battleCharacterModel; //Field offset: 0x38
		public SkyController skyController; //Field offset: 0x40
		public IInputHandler handler; //Field offset: 0x48
		public IDisposable disposableContent; //Field offset: 0x50

		public <>c__DisplayClass1_0() { }

		internal int <.ctor>b__0() { }

		internal bool <.ctor>b__1() { }

		internal LocalizedString <.ctor>b__2() { }

		internal void <.ctor>b__3() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public BattleSkinCenterDialogUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, Transform topDialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, BattleScreenContent battleScreenContent, BattleModel battleModel, IRoomConnections roomConnections, RoomConnectionInfo battleConnectionInfo, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

