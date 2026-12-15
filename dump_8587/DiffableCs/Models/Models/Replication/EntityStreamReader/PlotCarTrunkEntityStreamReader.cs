namespace Models.Replication.EntityStreamReader;

public class PlotCarTrunkEntityStreamReader : RuntimeEntityStreamReader
{
	private readonly EntitiesParamsModel _paramsModel; //Field offset: 0x20

	public PlotCarTrunkEntityStreamReader(EntitiesParamsModel paramsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap) { }

	protected virtual bool TryReadParams(int entityId, IBinaryReadStream stream) { }

}

