namespace Game.Battle.UiUpdater;

public class BattleUiUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlayerRoleDescription, Boolean> <>9__1_3; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__1_3(PlayerRoleDescription _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public IBattleEntitiesModel battleEntitiesModel; //Field offset: 0x10
		public BattleModel battleModel; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal int <.ctor>b__0() { }

		internal SkinCenterModel <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public IDisposableContent<CurrenciesView> currenciesContent; //Field offset: 0x10
		public IDisposableContent<PartyMemberPanelsView> partyContent; //Field offset: 0x18
		public IDisposableContent<SlotTooltipMiniView> tooltipMiniContent; //Field offset: 0x20
		public IDisposableContent<PersonalNotificationView> personalNotificationContent; //Field offset: 0x28
		public IDisposableContent<PersonalNotificationView> personalCodexNotificationContent; //Field offset: 0x30
		public IDisposableContent<PersonalNotificationView> personalShopPackNotificationContent; //Field offset: 0x38
		public IDisposableContent<PercentBuffNotificationView> percentBuffNotificationContent; //Field offset: 0x40
		public IDisposable playerPanelContent; //Field offset: 0x48
		public IDisposableContent<ResourcePopupContainerView> resourcePopupContainer; //Field offset: 0x50

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_2
	{
		public MapVehicleData mapCopVehicleData; //Field offset: 0x10

		public <>c__DisplayClass1_2() { }

		internal bool <.ctor>b__4(PlayerRoleDescription role) { }

		internal bool <.ctor>b__5(PlayerRoleDescription role) { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public BattleUiUpdater(BattleScreenView battleScreenView, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IBattleUiView uiView, ITopBattleUIView topBattleUIView, TimeModel timeModel, AimPointerView aimPointerView, AimSightsUiView aimSightsUiView, IRoomConnections roomConnections, RoomConnectionInfo battleConnectionInfo, LocationScreenViewModel locationScreenViewModel, LocationDescription locationDescription, CopsRoleData copsRoleData, ShooterData shooterData, IScreenModel reconnectScreenModel, IScreenFactory screenFactory, UiContainersView uiContainersView, IScheduler scheduler, BattleModeDescription battleMode, RenderTexture renderTextureMinimap, IBattleInputDataModel battleInputDataModel, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, ReputationNewAwardModel reputationNewAwardModel, InputActions inputActions, INow now, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

