namespace Game.Realm.SkinCenter;

public class RealmSkinCenterDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__1_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__1_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public INow now; //Field offset: 0x18
		public InputHandlersManager inputHandlersManager; //Field offset: 0x20

		public <>c__DisplayClass1_0() { }

		internal int <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public IInputHandler handler; //Field offset: 0x10
		public IDisposable disposableContent; //Field offset: 0x18
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__2() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public RealmSkinCenterDialogUpdater(GlobalModel globalModel, RealmScreenContent screenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, Transform topDialogContainer, IRoomConnections roomConnections, RoomConnectionInfo regionUserConnectionInfo, InputActions inputActions, InputHandlersManager inputHandlersManager, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

