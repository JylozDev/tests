namespace Models.Replication.EntityStreamReader;

public abstract class LocationEntityStreamReader : IEntityStreamReader
{
	private readonly ReadOnlyEnum<T> _enum; //Field offset: 0x0

	protected LocationEntityStreamReader`1(ReadOnlyEnum<T> enum) { }

	protected abstract int GetEntityId(T description) { }

	public override bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId) { }

	public override bool TryReadWithParams(IBinaryReadStream stream, out int entityId) { }

}

