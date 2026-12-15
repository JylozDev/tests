namespace Framework.Rpc.Serializer;

public class ByteSerializer : ISerializer<Byte>
{

	public ByteSerializer() { }

	[NullableContext(1)]
	public override void Put(byte value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out byte value) { }

}

