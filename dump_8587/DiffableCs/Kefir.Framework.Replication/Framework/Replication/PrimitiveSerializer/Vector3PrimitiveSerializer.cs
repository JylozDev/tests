namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class Vector3PrimitiveSerializer : IPrimitiveSerializer<Vector3>
{

	public Vector3PrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out Vector3 value) { }

	public override bool TryReadValue(IValue rawValue, out Vector3 value) { }

	public override void WriteBinary(Vector3 value, IBinaryWriteStream stream) { }

	public override void WriteValue(Vector3 value, IStream stream) { }

}

