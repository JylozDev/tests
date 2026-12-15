namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class FloatPrimitiveSerializer : IPrimitiveSerializer<Single>
{

	public FloatPrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out float value) { }

	public override bool TryReadValue(IValue rawValue, out float value) { }

	public override void WriteBinary(float value, IBinaryWriteStream stream) { }

	public override void WriteValue(float value, IStream stream) { }

}

