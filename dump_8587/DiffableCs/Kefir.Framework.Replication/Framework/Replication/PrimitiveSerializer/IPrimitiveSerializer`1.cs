namespace Framework.Replication.PrimitiveSerializer;

[NullableContext(1)]
public interface IPrimitiveSerializer
{

	public bool TryReadBinary(IBinaryReadStream stream, out T value) { }

	public bool TryReadValue(IValue rawValue, out T value) { }

	public void WriteBinary(T value, IBinaryWriteStream stream) { }

	public void WriteValue(T value, IStream stream) { }

}

