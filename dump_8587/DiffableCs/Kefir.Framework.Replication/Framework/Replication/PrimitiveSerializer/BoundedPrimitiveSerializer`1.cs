namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public abstract class BoundedPrimitiveSerializer : IPrimitiveSerializer<T>
{
	protected readonly T _minValue; //Field offset: 0x0
	protected readonly T _maxValue; //Field offset: 0x0

	protected BoundedPrimitiveSerializer`1(T minValue, T maxValue) { }

	public abstract bool TryReadBinary(IBinaryReadStream stream, out T value) { }

	public abstract bool TryReadValue(IValue rawValue, out T value) { }

	public abstract void WriteBinary(T value, IBinaryWriteStream stream) { }

	public abstract void WriteValue(T value, IStream stream) { }

}

