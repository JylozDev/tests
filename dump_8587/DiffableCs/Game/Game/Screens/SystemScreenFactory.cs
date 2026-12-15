namespace Game.Screens;

public class SystemScreenFactory : ScreenFactory
{
	private readonly GameModel _gameModel; //Field offset: 0x18
	private readonly ViewContainer _viewContainer; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x30
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x38

	public SystemScreenFactory(GameModel gameModel, ViewContainer viewContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, ConnectGameLoggerModel connectGameLoggerModel) { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateHardwareWarningDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateMobileConnectionDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateReconnectDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateReloadAddressablesDialog() { }

}

