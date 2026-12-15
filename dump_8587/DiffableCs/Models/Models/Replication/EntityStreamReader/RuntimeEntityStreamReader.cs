namespace Models.Replication.EntityStreamReader;

public abstract class RuntimeEntityStreamReader : IEntityStreamReader
{
	private readonly int _maxCount; //Field offset: 0x10
	private readonly ReplicationIndexesMap _replicationIndexesMap; //Field offset: 0x18

	protected RuntimeEntityStreamReader(int maxCount, ReplicationIndexesMap replicationIndexesMap) { }

	private bool TryReadIndex(IBinaryReadStream stream, out int index) { }

	protected abstract bool TryReadParams(int entityId, IBinaryReadStream stream) { }

	public override bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId) { }

	public override bool TryReadWithParams(IBinaryReadStream stream, out int entityId) { }

}

