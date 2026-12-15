namespace Game.Battle;

public class BattleScreenUpdater : IUpdater
{
	private readonly GameObject _mainEventObject; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18

	public BattleScreenUpdater(INow now, GlobalModel globalModel, StartGameModel startGameModel, NetworkStatusModel networkStatusModel, GameObject mainEventObject, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager, RoomConnectionInfo battleConnectionInfo, IScreenModel reconnectScreenModel, UiContainersView uiContainersView, Action<BattleModel> registerBattleModelForTesters, LocationDescription location, GameConfig gameConfig) { }

	public override void Update() { }

}

