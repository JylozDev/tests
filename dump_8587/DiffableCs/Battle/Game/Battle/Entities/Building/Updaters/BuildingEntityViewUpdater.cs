namespace Game.Battle.Entities.Building.Updaters;

public class BuildingEntityViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	[CompilerGenerated]
	private sealed class <GetRandomLootUpdaters>d__3 : IEnumerable<IStoppedUpdater>, IEnumerable, IEnumerator<IStoppedUpdater>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IStoppedUpdater <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private BuildingEntityModel entityModel; //Field offset: 0x28
		public BuildingEntityModel <>3__entityModel; //Field offset: 0x30
		private UpdaterPool updaterPool; //Field offset: 0x38
		public UpdaterPool <>3__updaterPool; //Field offset: 0x40
		private IRegisterDisposable registerDisposable; //Field offset: 0x48
		public IRegisterDisposable <>3__registerDisposable; //Field offset: 0x50
		private BattleModel battleModel; //Field offset: 0x58
		public BattleModel <>3__battleModel; //Field offset: 0x60
		private LocationScreenViewModel locationScreenViewModel; //Field offset: 0x68
		public LocationScreenViewModel <>3__locationScreenViewModel; //Field offset: 0x70
		private GlobalScreenContent globalScreenContent; //Field offset: 0x78
		public GlobalScreenContent <>3__globalScreenContent; //Field offset: 0x80
		private BattleScreenContent battleScreenContent; //Field offset: 0x88
		public BattleScreenContent <>3__battleScreenContent; //Field offset: 0x90
		private ITargetSubsystem targetSubsystem; //Field offset: 0x98
		public ITargetSubsystem <>3__targetSubsystem; //Field offset: 0xA0
		private PersonalNotificationModel personalNotificationModel; //Field offset: 0xA8
		public PersonalNotificationModel <>3__personalNotificationModel; //Field offset: 0xB0
		private GlobalUISoundModel uiSoundModel; //Field offset: 0xB8
		public GlobalUISoundModel <>3__uiSoundModel; //Field offset: 0xC0
		private ScopesLoadingModel scopesLoadingModel; //Field offset: 0xC8
		public ScopesLoadingModel <>3__scopesLoadingModel; //Field offset: 0xD0
		private IEnumerator<RandomLootObjectModel> <>7__wrap1; //Field offset: 0xD8

		private override IStoppedUpdater System.Collections.Generic.IEnumerator<Core.Updater.IStoppedUpdater>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetRandomLootUpdaters>d__3(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IStoppedUpdater> System.Collections.Generic.IEnumerable<Core.Updater.IStoppedUpdater>.GetEnumerator() { }

		[DebuggerHidden]
		private override IStoppedUpdater System.Collections.Generic.IEnumerator<Core.Updater.IStoppedUpdater>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetStaticLootUpdaters>d__4 : IEnumerable<IStoppedUpdater>, IEnumerable, IEnumerator<IStoppedUpdater>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IStoppedUpdater <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private BuildingEntityModel entityModel; //Field offset: 0x28
		public BuildingEntityModel <>3__entityModel; //Field offset: 0x30
		private UpdaterPool updaterPool; //Field offset: 0x38
		public UpdaterPool <>3__updaterPool; //Field offset: 0x40
		private IRegisterDisposable registerDisposable; //Field offset: 0x48
		public IRegisterDisposable <>3__registerDisposable; //Field offset: 0x50
		private LocationScreenViewModel locationScreenViewModel; //Field offset: 0x58
		public LocationScreenViewModel <>3__locationScreenViewModel; //Field offset: 0x60
		private GlobalScreenContent globalScreenContent; //Field offset: 0x68
		public GlobalScreenContent <>3__globalScreenContent; //Field offset: 0x70
		private BattleScreenContent battleScreenContent; //Field offset: 0x78
		public BattleScreenContent <>3__battleScreenContent; //Field offset: 0x80
		private BattleModel battleModel; //Field offset: 0x88
		public BattleModel <>3__battleModel; //Field offset: 0x90
		private ITargetSubsystem targetSubsystem; //Field offset: 0x98
		public ITargetSubsystem <>3__targetSubsystem; //Field offset: 0xA0
		private PersonalNotificationModel personalNotificationModel; //Field offset: 0xA8
		public PersonalNotificationModel <>3__personalNotificationModel; //Field offset: 0xB0
		private GlobalUISoundModel uiSoundModel; //Field offset: 0xB8
		public GlobalUISoundModel <>3__uiSoundModel; //Field offset: 0xC0
		private IEnumerator<StaticLootObjectModel> <>7__wrap1; //Field offset: 0xC8

		private override IStoppedUpdater System.Collections.Generic.IEnumerator<Core.Updater.IStoppedUpdater>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetStaticLootUpdaters>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IStoppedUpdater> System.Collections.Generic.IEnumerable<Core.Updater.IStoppedUpdater>.GetEnumerator() { }

		[DebuggerHidden]
		private override IStoppedUpdater System.Collections.Generic.IEnumerator<Core.Updater.IStoppedUpdater>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public BuildingEntityViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	[IteratorStateMachine(typeof(<GetRandomLootUpdaters>d__3))]
	private static IEnumerable<IStoppedUpdater> GetRandomLootUpdaters(BuildingEntityModel entityModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ScopesLoadingModel scopesLoadingModel, UpdaterPool updaterPool) { }

	[IteratorStateMachine(typeof(<GetStaticLootUpdaters>d__4))]
	private static IEnumerable<IStoppedUpdater> GetStaticLootUpdaters(BuildingEntityModel entityModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool) { }

	public BuildingEntityViewUpdater Init(BuildingEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, ITargetSubsystem targetSubsystem, PhysicsSceneModel physicsSceneModel, LocationScreenViewModel locationScreenViewModel, CrouchStandUpModel crouchStandUpModel, GlobalScreenContent globalScreenContent, InputActions inputActions, IRoomConnection battleRoomConnection, INow now, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

