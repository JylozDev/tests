namespace Framework.Rpc.Serializer;

[Nullable(0)]
[NullableContext(1)]
public class ReferenceSerializer : ISerializer<T>
{
	private readonly IEnum<T> _enum; //Field offset: 0x0

	public ReferenceSerializer`1(IEnum<T> enum) { }

	public override void Put(T value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out T value) { }

}

