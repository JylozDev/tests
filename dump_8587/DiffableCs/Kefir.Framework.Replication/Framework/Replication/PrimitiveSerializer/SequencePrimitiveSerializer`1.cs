namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public abstract class SequencePrimitiveSerializer : IPrimitiveSerializer<T>
{
	protected readonly int _maxLength; //Field offset: 0x0

	protected SequencePrimitiveSerializer`1(int maxLength) { }

	public abstract bool TryReadBinary(IBinaryReadStream stream, out T value) { }

	public abstract bool TryReadValue(IValue rawValue, out T value) { }

	public abstract void WriteBinary(T value, IBinaryWriteStream stream) { }

	public abstract void WriteValue(T value, IStream stream) { }

}

