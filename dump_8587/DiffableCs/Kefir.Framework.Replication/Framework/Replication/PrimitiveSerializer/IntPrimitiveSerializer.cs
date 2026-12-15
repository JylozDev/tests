namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class IntPrimitiveSerializer : BoundedPrimitiveSerializer<Int32>
{

	public IntPrimitiveSerializer(int minValue, int maxValue) { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out int value) { }

	public virtual bool TryReadValue(IValue rawValue, out int value) { }

	public virtual void WriteBinary(int value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(int value, IStream stream) { }

}

