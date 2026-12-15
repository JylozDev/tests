namespace Game.Battle.Network;

public class BattleIncomingPacketsUpdater : IUpdater
{
	private const long DataStallMs = 400; //Field offset: 0x0
	private readonly IRoomConnection _roomConnection; //Field offset: 0x10
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x18
	private readonly IBattleDataPacketsModel<BattleDataPacket> _packetsModel; //Field offset: 0x20
	private readonly TimeModel _timeModel; //Field offset: 0x28
	private readonly ReceivedRequestsModel _receivedRequestsModel; //Field offset: 0x30
	private readonly ICollection<ClientNotification> _clientNotifications; //Field offset: 0x38
	private readonly IIncomingDebugShotsModel _incomingDebugShotsModel; //Field offset: 0x40
	private readonly IIncomingPhysicsDebugDataModel _incomingPhysicsDebugDataModel; //Field offset: 0x48
	private readonly ICheatModel _cheatModel; //Field offset: 0x50
	private readonly IReadClientNotificationSerializer _readClientNotificationSerializer; //Field offset: 0x58
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x60
	private readonly IPhysicsDebugTickDataSerializer _physicsDebugTickDataSerializer; //Field offset: 0x68
	private readonly DebugNetModel _debugNetModel; //Field offset: 0x70
	private readonly PacketStatsModel _packetStatsModel; //Field offset: 0x78
	private readonly IShotDebugInfoSerializer _debugShotsInfoSerializer; //Field offset: 0x80
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x88
	private readonly GameSettingsModel _gameSettingModel; //Field offset: 0x90
	private readonly EosAntiCheatModel _eosAntiCheatModel; //Field offset: 0x98
	private readonly BattleReplicationStatsModel _battleReplicationStatsModel; //Field offset: 0xA0
	private readonly BattleReadyForUpdatesModel _readyForUpdatesModel; //Field offset: 0xA8

	public BattleIncomingPacketsUpdater(IRoomConnection roomConnection, IDataTickModel dataTickModel, IBattleDataPacketsModel<BattleDataPacket> packetsModel, TimeModel timeModel, ReceivedRequestsModel receivedRequestsModel, ICollection<ClientNotification> clientNotifications, IIncomingDebugShotsModel incomingDebugShotsModel, IIncomingPhysicsDebugDataModel incomingPhysicsDebugDataModel, ICheatModel cheatModel, IReadClientNotificationSerializer readClientNotificationSerializer, IDelayedResponsesModel delayedResponsesModel, IPhysicsDebugTickDataSerializer physicsDebugTickDataSerializer, DebugNetModel debugNetModel, PacketStatsModel packetStatsModel, IShotDebugInfoSerializer debugShotsInfoSerializer, DebugBattleReplicationModel debugBattleReplicationModel, GameSettingsModel gameSettingModel, EosAntiCheatModel eosAntiCheatModel, BattleReplicationStatsModel battleReplicationStatsModel, BattleReadyForUpdatesModel readyForUpdatesModel) { }

	private void AddPacketStat(NetworkStatsPacketType networkStatsPacketType, int size) { }

	private void CountDataStall(long clientReceiveTs) { }

	private bool TryReadInputsBufferTimes(IBinaryReadStream stream) { }

	private bool TryReadPacket(BattleNetworkPacketType battleNetworkPacketType, IBinaryReadStream stream, int packetSize, long clientReceiveTs, long currentDataTickIndex, bool isPacketStatsEnabled) { }

	public override void Update() { }

	private bool WasDataReceivedInBattle() { }

}

