namespace ClientCore.Replication.ReadCharacterSerializer;

public class ReadCharacterSerializer : IReadCharacterSerializer
{
	private readonly IDataModel _dataModel; //Field offset: 0x10
	private readonly IReadBinarySerializer _readFromSerializer; //Field offset: 0x18
	private readonly IReadBinarySerializer _readUpdateSerializer; //Field offset: 0x20
	private readonly IDataUpdates _dataUpdates; //Field offset: 0x28
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x30

	public ReadCharacterSerializer(IDataModel dataModel, IDataUpdates dataUpdates, DebugBattleReplicationModel debugBattleReplicationModel) { }

	public override void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex) { }

	public override void ReadWhole(IBinaryReadStream stream, long tickIndex) { }

	private void SaveUpdate(IBinaryReadStream stream, long tickIndex, IReadBinarySerializer serializer) { }

}

