namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class Vector2PrimitiveSerializer : IPrimitiveSerializer<Vector2>
{

	public Vector2PrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out Vector2 value) { }

	public override bool TryReadValue(IValue rawValue, out Vector2 value) { }

	public override void WriteBinary(Vector2 value, IBinaryWriteStream stream) { }

	public override void WriteValue(Vector2 value, IStream stream) { }

}

