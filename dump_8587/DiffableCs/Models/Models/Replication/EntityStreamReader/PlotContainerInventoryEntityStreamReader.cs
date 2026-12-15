namespace Models.Replication.EntityStreamReader;

public class PlotContainerInventoryEntityStreamReader : RuntimeEntityStreamReader
{
	private readonly EntitiesParamsModel _entitiesParamsModel; //Field offset: 0x20

	public PlotContainerInventoryEntityStreamReader(EntitiesParamsModel entitiesParamsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap) { }

	protected virtual bool TryReadParams(int entityId, IBinaryReadStream stream) { }

}

