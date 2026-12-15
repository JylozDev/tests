namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class LongPrimitiveSerializer : BoundedPrimitiveSerializer<Int64>
{

	public LongPrimitiveSerializer(long minValue, long maxValue) { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out long value) { }

	public virtual bool TryReadValue(IValue rawValue, out long value) { }

	public virtual void WriteBinary(long value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(long value, IStream stream) { }

}

