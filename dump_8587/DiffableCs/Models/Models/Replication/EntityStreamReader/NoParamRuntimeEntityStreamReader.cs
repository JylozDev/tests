namespace Models.Replication.EntityStreamReader;

public class NoParamRuntimeEntityStreamReader : RuntimeEntityStreamReader
{

	public NoParamRuntimeEntityStreamReader(int maxCount, ReplicationIndexesMap replicationIndexesMap) { }

	protected virtual bool TryReadParams(int entityId, IBinaryReadStream stream) { }

}

