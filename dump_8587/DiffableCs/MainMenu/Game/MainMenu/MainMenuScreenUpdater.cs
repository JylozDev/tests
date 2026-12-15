namespace Game.MainMenu;

public class MainMenuScreenUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputs; //Field offset: 0x18
		public MainMenuScreenUpdater <>4__this; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal int <.ctor>b__1() { }

		internal int <.ctor>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public IDisposableContent<PersonalNotificationView> personalNotificationContent; //Field offset: 0x10
		public IDisposableContent<PersonalNotificationView> personalCodexNotificationContent; //Field offset: 0x18
		public IDisposableContent<PersonalNotificationView> personalShopPackNotificationContent; //Field offset: 0x20
		public IDisposableContent<PercentBuffNotificationView> percentBuffNotificationView; //Field offset: 0x28
		public IDisposableContent<CurrenciesView> currenciesContent; //Field offset: 0x30
		public IDisposableContent<SlotTooltipMiniView> tooltipMiniContent; //Field offset: 0x38
		public MainMenuInputActionUpdater inputActionUpdater; //Field offset: 0x40
		public IDisposableContent<WhitespacesTrimInputValidator> validatorContent; //Field offset: 0x48
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x50

		public <>c__DisplayClass4_1() { }

		internal void <.ctor>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10
	private readonly List<IUpdater> _introUpdater; //Field offset: 0x18
	private readonly MainMenuScreenFactory _mainMenuScreenFactory; //Field offset: 0x20
	private readonly MainMenuModel _mainMenuModel; //Field offset: 0x28

	public MainMenuScreenUpdater(GlobalModel globalModel, MainMenuScreenContent content, InputActions inputActions, InputHandlersManager inputs, IRegisterDisposable disposable, NetworkStatusModel networkStatusModel, ConnectionState connectionState, BuiltInScreenContent builtInScreenContent, GlobalScreenContent globalScreenContent, UiContainersView uiContainersView, IRoomConnections roomConnections, IInitedModel regionUserInitedModel, GameConfig gameConfig) { }

	public override void Update() { }

}

