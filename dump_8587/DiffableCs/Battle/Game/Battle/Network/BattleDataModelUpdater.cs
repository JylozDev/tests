namespace Game.Battle.Network;

public class BattleDataModelUpdater : IUpdater
{
	private const long _dataCacheTime = 600000; //Field offset: 0x0
	private readonly IApplyDataUpdater _applyDataUpdater; //Field offset: 0x10
	private readonly ICachedDataUpdater _cachedDataUpdater; //Field offset: 0x18
	private readonly BattleIncomingPacketsUpdater _battleIncomingPacketsUpdater; //Field offset: 0x20
	private readonly IUpdater _readyForUpdatesUpdater; //Field offset: 0x28
	private readonly TimeModel _time; //Field offset: 0x30

	public BattleDataModelUpdater(BattleModel battleModel, RegionUserBattleRoomModel battleRoomModel, ICollection<ClientNotification> clientNotifications, IRoomConnection roomConnection, DataTickModel dataTickModel, IDataUpdatesModel dataUpdatesModel, DataModels dataModels, IUpdatedEntitiesModel updatedEntitiesModel, ReceivedRequestsModel receivedRequestsModel, DebugBattleReplicationModel debugBattleReplicationModel, GameSettingsModel gameSettingsModel, EosAntiCheatModel eosAntiCheatModel, BattleReplicationStatsModel battleReplicationStatsModel, LoadingModel loadingModel) { }

	public override void Update() { }

}

