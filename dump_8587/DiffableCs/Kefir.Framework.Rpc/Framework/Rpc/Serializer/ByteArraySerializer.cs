namespace Framework.Rpc.Serializer;

[Nullable(0)]
[NullableContext(1)]
public class ByteArraySerializer : ISerializer<Byte[]>
{

	public ByteArraySerializer() { }

	public override void Put(Byte[] value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out Byte[] value) { }

}

