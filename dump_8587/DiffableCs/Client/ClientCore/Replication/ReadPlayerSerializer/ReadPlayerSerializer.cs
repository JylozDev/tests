namespace ClientCore.Replication.ReadPlayerSerializer;

public class ReadPlayerSerializer : IReadPlayerSerializer
{
	private readonly IDataModels _dataModels; //Field offset: 0x10
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x18

	public ReadPlayerSerializer(IDataModels dataModels, DebugBattleReplicationModel debugBattleReplicationModel) { }

	public override void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex) { }

	public override void ReadWhole(IBinaryReadStream stream, long tickIndex) { }

}

