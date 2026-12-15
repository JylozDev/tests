namespace Framework.Replication.PrimitiveSerializer;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ByteArrayPrimitiveSerializer : SequencePrimitiveSerializer<Byte[]>
{

	public ByteArrayPrimitiveSerializer(int maxLength) { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out Byte[] value) { }

	public virtual bool TryReadValue(IValue rawValue, out Byte[] value) { }

	public virtual void WriteBinary(Byte[] value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(Byte[] value, IStream stream) { }

}

