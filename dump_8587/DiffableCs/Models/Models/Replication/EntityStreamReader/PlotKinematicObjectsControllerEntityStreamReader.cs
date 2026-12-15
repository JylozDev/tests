namespace Models.Replication.EntityStreamReader;

public class PlotKinematicObjectsControllerEntityStreamReader : RuntimeEntityStreamReader
{
	private readonly EntitiesParamsModel _entitiesParamsModel; //Field offset: 0x20

	public PlotKinematicObjectsControllerEntityStreamReader(EntitiesParamsModel entitiesParamsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap) { }

	private bool TryReadIndex(IBinaryReadStream stream, out int index) { }

	protected virtual bool TryReadParams(int entityId, IBinaryReadStream stream) { }

}

