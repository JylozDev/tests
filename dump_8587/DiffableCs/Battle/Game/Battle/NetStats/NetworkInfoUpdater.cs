namespace Game.Battle.NetStats;

public class NetworkInfoUpdater : IUpdater
{
	private readonly NetStatsView _netStatsView; //Field offset: 0x10
	private readonly NetGraphView _netGraphView; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettingModel; //Field offset: 0x20
	private readonly IUpdater _netStatsUpdater; //Field offset: 0x28
	private readonly IUpdater _netGraphUpdater; //Field offset: 0x30

	public NetworkInfoUpdater(NetStatsView netStatsView, NetGraphView netGraphView, IBattleInputDataModel battleInputModel, BattleModel battleModel, IRoomConnection connection, RoomConnectionInfo battleConnectionInfo, GameSettingsModel gameSettingModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

