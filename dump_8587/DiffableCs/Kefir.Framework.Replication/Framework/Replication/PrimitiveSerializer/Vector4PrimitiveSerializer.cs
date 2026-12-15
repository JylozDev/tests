namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class Vector4PrimitiveSerializer : IPrimitiveSerializer<Vector4>
{

	public Vector4PrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out Vector4 value) { }

	public override bool TryReadValue(IValue rawValue, out Vector4 value) { }

	public override void WriteBinary(Vector4 value, IBinaryWriteStream stream) { }

	public override void WriteValue(Vector4 value, IStream stream) { }

}

