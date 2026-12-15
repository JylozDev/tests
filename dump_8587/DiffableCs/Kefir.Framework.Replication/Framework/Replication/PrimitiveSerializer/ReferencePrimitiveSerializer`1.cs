namespace Framework.Replication.PrimitiveSerializer;

[Nullable(0)]
[NullableContext(1)]
public class ReferencePrimitiveSerializer : IPrimitiveSerializer<T>
{
	private readonly IEnum<T> _enum; //Field offset: 0x0

	public ReferencePrimitiveSerializer`1(IEnum<T> enum) { }

	public override bool TryReadBinary(IBinaryReadStream stream, out T value) { }

	public override bool TryReadValue(IValue rawValue, out T value) { }

	public override void WriteBinary(T value, IBinaryWriteStream stream) { }

	public override void WriteValue(T value, IStream stream) { }

}

