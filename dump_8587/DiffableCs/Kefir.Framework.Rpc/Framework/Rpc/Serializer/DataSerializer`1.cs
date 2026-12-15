namespace Framework.Rpc.Serializer;

[Nullable(0)]
[NullableContext(1)]
public class DataSerializer : ISerializer<T>
{
	private static readonly WriteBinarySerializer _writeBinarySerializer; //Field offset: 0x0
	private static readonly FromBinarySerializer _readBinarySerializer; //Field offset: 0x0
	private readonly Func<T> _factory; //Field offset: 0x0

	private static DataSerializer`1() { }

	public DataSerializer`1(Func<T> factory) { }

	public override void Put(T value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out T value) { }

}

