namespace Game.Global.Clan.ClanDialog;

public class ClanDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<TabView`1<ClanTabs>> <>9__1_0; //Field offset: 0x8
		public static Predicate<TabView`1<ClanTabs>> <>9__1_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__1_0(TabView<ClanTabs> t) { }

		internal bool <.ctor>b__1_1(TabView<ClanTabs> t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public IDisposable disposableContent; //Field offset: 0x20
		public IDisposableContent<OnlyDigitInputValidator> validatorContent; //Field offset: 0x28
		public ClanDialogInputUpdater handler; //Field offset: 0x30
		public ClanDialogModel dialogModel; //Field offset: 0x38

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__2() { }

	}

	private readonly CompositeUpdater _updaters; //Field offset: 0x10

	public ClanDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable, Transform dialogContainer, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, NetworkStatusModel networkStatusModel, ICoinsReadonlyModel coinsModel, CoinsAccessModel coinsAccessModel, Func<Boolean> hasActiveVehicle) { }

	public override void Update() { }

}

