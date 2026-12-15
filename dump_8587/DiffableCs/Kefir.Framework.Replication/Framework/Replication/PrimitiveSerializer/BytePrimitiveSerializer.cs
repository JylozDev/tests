namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class BytePrimitiveSerializer : BoundedPrimitiveSerializer<Byte>
{

	public BytePrimitiveSerializer(byte minValue, byte maxValue) { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out byte value) { }

	public virtual bool TryReadValue(IValue rawValue, out byte value) { }

	public virtual void WriteBinary(byte value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(byte value, IStream stream) { }

}

