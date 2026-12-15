namespace Game.Battle;

public class StartGameScreenFactory : ScreenFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public Func<ValueTuple`2<IUpdater, IRegisterDisposable>> action; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal ValueTuple<IUpdater, IRegisterDisposable> <Add>g__Wrap|0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x20
	private readonly IInitedModel _regionUserInitedModel; //Field offset: 0x28
	private readonly StartGameScreenContent _startGameScreenContent; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly InputActions _inputActions; //Field offset: 0x40
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x48
	private readonly UiContainersView _uiContainersView; //Field offset: 0x50
	private readonly IRoomConnections _roomConnections; //Field offset: 0x58
	private readonly SkinCenterModel _userSkinCenterModel; //Field offset: 0x60
	private readonly ConnectionState _connectionState; //Field offset: 0x68
	private readonly BuiltInScreenContent _builtInScreenContent; //Field offset: 0x70
	private readonly GameConfig _gameConfig; //Field offset: 0x78
	private readonly UpdaterPool _updaterPool; //Field offset: 0x80
	private readonly StartGameModel _startGameModel; //Field offset: 0x88

	public StartGameScreenFactory(GlobalModel globalModel, NetworkStatusModel networkStatusModel, IInitedModel regionUserInitedModel, StartGameScreenContent startGameScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InputHandlersManager inputHandlersManager, UiContainersView uiContainersView, IRoomConnections roomConnections, SkinCenterModel userSkinCenterModel, ConnectionState connectionState, BuiltInScreenContent builtInScreenContent, GameConfig gameConfig, StartGameModel startGameModel, UpdaterPool updaterPool) { }

	private void Add(ScreenModel model, Func<ValueTuple`2<IUpdater, IRegisterDisposable>> action) { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCharacterCustomizationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog() { }

}

