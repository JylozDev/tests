namespace Models.Replication.EntityStreamReader;

public class HelicopterTrunkEntityStreamReader : RuntimeEntityStreamReader
{
	private readonly EntitiesParamsModel _paramsModel; //Field offset: 0x20

	public HelicopterTrunkEntityStreamReader(EntitiesParamsModel paramsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap) { }

	protected virtual bool TryReadParams(int entityId, IBinaryReadStream stream) { }

}

