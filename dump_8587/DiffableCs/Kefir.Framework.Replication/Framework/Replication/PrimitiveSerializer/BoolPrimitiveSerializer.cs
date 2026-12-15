namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class BoolPrimitiveSerializer : IPrimitiveSerializer<Boolean>
{

	public BoolPrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out bool value) { }

	public override bool TryReadValue(IValue rawValue, out bool value) { }

	public override void WriteBinary(bool value, IBinaryWriteStream stream) { }

	public override void WriteValue(bool value, IStream stream) { }

}

