namespace Game.MainMenu;

public class MainMenuScreenFactory : ScreenFactory
{
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BuiltInScreenContent _builtInScreenContent; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly MainMenuModel _mainMenuModel; //Field offset: 0x30
	private readonly MainMenuScreenContent _mainMenuScreenContent; //Field offset: 0x38
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x40
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x48
	private readonly InputActions _inputActions; //Field offset: 0x50
	private readonly UiContainersView _uiContainersView; //Field offset: 0x58
	private readonly IRoomConnections _roomConnections; //Field offset: 0x60
	private readonly IInitedModel _regionUserInitedModel; //Field offset: 0x68
	private readonly GameConfig _gameConfig; //Field offset: 0x70
	private readonly MainMenuModalDialogFactory _mainMenuModalDialogFactory; //Field offset: 0x78
	private readonly UpdaterPool _updaterPool; //Field offset: 0x80

	public MainMenuScreenFactory(GlobalModel globalModel, MainMenuModalDialogFactory mainMenuModalDialogFactory, BuiltInScreenContent builtInScreenContent, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, UiContainersView uiContainersView, MainMenuModel mainMenuModel, MainMenuScreenContent mainMenuScreenContent, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections, IInitedModel regionUserInitedModel, GameConfig gameConfig, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	private int <CreateBattlePassPremiumDialog>b__20_0() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBattlePassPremiumDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBlackListDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateFutureUpdatesDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateMainMenuDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateReputationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSkinCenterDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateTutorialFinishDialog() { }

}

