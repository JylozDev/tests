namespace Game.Realm;

public class RealmScreenUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public Action<RealmModel> registerRealmModelForTesters; //Field offset: 0x18
		public InputHandlersManager inputs; //Field offset: 0x20

		public <>c__DisplayClass1_0() { }

		internal int <.ctor>b__0() { }

		internal SkinCenterModel <.ctor>b__1() { }

		internal int <.ctor>b__2() { }

		internal SkinCenterModel <.ctor>b__3() { }

		internal SkinCenterModel <.ctor>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public IDisposableContent<TopRealmUiView> topUiView; //Field offset: 0x10
		public IDisposable disposableContent; //Field offset: 0x18
		public IDisposableContent<RealmGridView> realmGridViewContent; //Field offset: 0x20
		public IDisposableContent<PartyMemberPanelsView> partyContent; //Field offset: 0x28
		public IDisposableContent<CurrenciesView> currenciesContent; //Field offset: 0x30
		public IDisposableContent<SlotTooltipMiniView> tooltipMiniContent; //Field offset: 0x38
		public IDisposableContent<PersonalNotificationView> personalNotificationContent; //Field offset: 0x40
		public IDisposableContent<PersonalNotificationView> personalCodexNotificationContent; //Field offset: 0x48
		public IDisposableContent<PersonalNotificationView> personalShopPackNotificationContent; //Field offset: 0x50
		public IDisposableContent<PercentBuffNotificationView> percentBuffNotificationContent; //Field offset: 0x58
		public IInputHandler inputHandler; //Field offset: 0x60
		public RealmScreenFactory realmScreenFactory; //Field offset: 0x68
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x70

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__5() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public RealmScreenUpdater(GlobalModel globalModel, RealmScreenContent content, InputActions inputActions, InputHandlersManager inputs, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, IRoomConnections roomConnections, RoomConnectionInfo regionUserConnectionInfo, UiContainersView uiContainersView, GameConfig gameConfig, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, Action<RealmModel> registerRealmModelForTesters, IRegisterDisposable disposable) { }

	public override void Update() { }

}

