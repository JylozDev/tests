namespace ClientCore.ApplyDataUpdater;

public class ApplyDataUpdater : IApplyDataUpdater
{
	private readonly BattleModeDescription _battleMode; //Field offset: 0x10
	private readonly BattleUserTypeDescription _userType; //Field offset: 0x18
	private readonly IDataModels _dataModels; //Field offset: 0x20
	private readonly DataTickModel _dataTickModel; //Field offset: 0x28
	private readonly IBattleDataPacketsModel<BattleDataPacket> _packetsModel; //Field offset: 0x30
	private readonly TimeModel _time; //Field offset: 0x38
	private readonly ICheatModel _cheatModel; //Field offset: 0x40
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x48
	private readonly IPrimitiveData<PlayerRoleDescription> _roleData; //Field offset: 0x50
	private readonly IReadBinarySerializer _readFromSerializer; //Field offset: 0x58
	private readonly IReadBattleEntitiesSerializer _battleEntitiesSerializer; //Field offset: 0x60
	private readonly IReadPlayerSerializer _playerSerializer; //Field offset: 0x68
	private readonly IReadCharacterSerializer _characterSerializer; //Field offset: 0x70
	private readonly List<BattleDataPacket> _packetsResult; //Field offset: 0x78

	public ApplyDataUpdater(BattleModeDescription battleMode, int playerEntityId, BattleUserTypeDescription userType, IDataModels dataModels, DataTickModel dataTickModel, IBattleDataPacketsModel<BattleDataPacket> packetsModel, TimeModel time, BattleEntityReadDescriptions battleEntityReadDescriptions, IUpdatedEntitiesModel updatedEntitiesModel, IDataUpdatesModel dataUpdatesModel, ICheatModel cheatModel, IReplicatedEntitiesEventsData replicatedEntitiesEventsData, Dictionary<Int32, IDataModel> cachedData, LocationDescriptionEntitiesDataModel locationDescriptionEntitiesDataModel, IReadBinarySerializer readFromSerializer, IReadBinarySerializer readUpdateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream, DebugBattleReplicationModel debugBattleReplicationModel, ReplicationIndexesMaps replicationIndexesMaps) { }

	private void ApplyBattleDataPacket(BattleDataPacket packet) { }

	private void ReadDiffData(PlayerRoleDescription role, long fromTickIndex, long toTickIndex, IBinaryReadStream stream) { }

	private PlayerRoleDescription ReadRoleFromStream(IBinaryReadStream stream) { }

	private void ReadWholeData(PlayerRoleDescription role, long tickIndex, IBinaryReadStream stream) { }

	public override void Update() { }

	private void UpdateBackups(long newBackupTickIndex, long oldBackupTickIndex) { }

	private void UpdateLastServerUpdateTs(long tickIndex) { }

}

