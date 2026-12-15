namespace Game;

public class ScreenManager : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly GameModel _gameModel; //Field offset: 0x18
	private readonly ViewContainer _viewContainer; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly InputActions _inputActions; //Field offset: 0x30
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x38
	private readonly GameConfig _gameConfig; //Field offset: 0x40
	private IUpdater _loadingScreenUpdater; //Field offset: 0x48
	private IUpdater _currentUpdater; //Field offset: 0x50

	public ScreenManager(INow now, GameModel gameModel, ViewContainer viewContainer, IRoomConnections roomConnections, InputActions inputActions, InputHandlersManager inputHandlersManager, GameConfig gameConfig) { }

	[CompilerGenerated]
	private void <Register>b__18_0() { }

	private BattleScreenUpdater ConstructBattleUpdater(IRegisterDisposable disposable, LocationDescription location) { }

	public IDisposable CreateBattleUpdater() { }

	public void CreateLoadingScreenUpdater() { }

	public IDisposable CreateMainMenuScreenUpdater() { }

	public IDisposable CreateRealmUpdater() { }

	public IDisposable CreateStartGameUpdater() { }

	private IDisposable Register(RegisterDisposable disposable, IUpdater updater) { }

	private void RegisterBattleModelForTesters(BattleModel battleModel) { }

	private void RegisterRealmModelForTesters(RealmModel realmModel) { }

	public override void Update() { }

}

