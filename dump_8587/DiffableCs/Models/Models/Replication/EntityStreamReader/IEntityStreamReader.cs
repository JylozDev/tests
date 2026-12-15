namespace Models.Replication.EntityStreamReader;

public interface IEntityStreamReader
{

	public bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId) { }

	public bool TryReadWithParams(IBinaryReadStream stream, out int entityId) { }

}

