namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class DoublePrimitiveSerializer : IPrimitiveSerializer<Double>
{

	public DoublePrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out double value) { }

	public override bool TryReadValue(IValue rawValue, out double value) { }

	public override void WriteBinary(double value, IBinaryWriteStream stream) { }

	public override void WriteValue(double value, IStream stream) { }

}

