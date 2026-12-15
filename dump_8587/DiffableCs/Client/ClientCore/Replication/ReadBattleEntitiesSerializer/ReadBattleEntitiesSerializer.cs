namespace ClientCore.Replication.ReadBattleEntitiesSerializer;

public class ReadBattleEntitiesSerializer : IReadBattleEntitiesSerializer
{
	private readonly IBattleEntityDataModels _battleEntityDataModels; //Field offset: 0x10
	private readonly IDataUpdatesModel _dataUpdatesModel; //Field offset: 0x18
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x20
	private readonly IReplicatedEntitiesEventsData _replicatedEntitiesEventsData; //Field offset: 0x28
	private readonly Dictionary<Int32, IDataModel> _cachedData; //Field offset: 0x30
	private readonly ILocationDescriptionEntitiesDataModel _locationDescriptionEntitiesDataModel; //Field offset: 0x38
	private readonly IReadBinarySerializer _readFromSerializer; //Field offset: 0x40
	private readonly IReadBinarySerializer _readUpdateSerializer; //Field offset: 0x48
	private readonly IWriteBinarySerializer _writeSerializer; //Field offset: 0x50
	private readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x58
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x60
	private readonly BattleEntityReadDescriptions _battleEntityReadDescriptions; //Field offset: 0x68
	private readonly ReplicationIndexesMaps _replicationIndexesMaps; //Field offset: 0x70
	private readonly Dictionary<Int32, BattleEntityReplicationDescription> _entityReplicationDescriptions; //Field offset: 0x78

	public ReadBattleEntitiesSerializer(IBattleEntityDataModels battleEntityDataModels, IDataUpdatesModel dataUpdatesModel, IUpdatedEntitiesModel updatedEntitiesModel, BattleEntityReadDescriptions battleEntityReadDescriptions, IReplicatedEntitiesEventsData replicatedEntitiesEventsData, Dictionary<Int32, IDataModel> cachedData, LocationDescriptionEntitiesDataModel locationDescriptionEntitiesDataModel, IReadBinarySerializer readFromSerializer, IReadBinarySerializer readUpdateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream, DebugBattleReplicationModel debugBattleReplicationModel, ReplicationIndexesMaps replicationIndexesMaps) { }

	public override void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex) { }

	public override void ReadWhole(IBinaryReadStream stream, long tickIndex) { }

	private void RemoveEntityReplicationIndex(int entityId) { }

	private void SaveUpdate(int id, IDataModel dataModel, IBinaryReadStream stream, long tickIndex, IReadBinarySerializer serializer) { }

	private bool TryGetDataModel(int entityId, BattleEntityReadDescription battleEntityReadDescription, out IDataModel dataModel) { }

}

