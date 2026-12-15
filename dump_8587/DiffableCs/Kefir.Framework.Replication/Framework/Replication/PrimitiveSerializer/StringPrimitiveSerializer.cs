namespace Framework.Replication.PrimitiveSerializer;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class StringPrimitiveSerializer : SequencePrimitiveSerializer<String>
{

	public StringPrimitiveSerializer(int maxLength) { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out string value) { }

	public virtual bool TryReadValue(IValue rawValue, out string value) { }

	public virtual void WriteBinary(string value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(string value, IStream stream) { }

}

