namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class ShortPrimitiveSerializer : BoundedPrimitiveSerializer<Int16>
{

	public ShortPrimitiveSerializer(short minValue, short maxValue) { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out short value) { }

	public virtual bool TryReadValue(IValue rawValue, out short value) { }

	public virtual void WriteBinary(short value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(short value, IStream stream) { }

}

