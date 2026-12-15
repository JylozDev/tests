namespace Framework.Rpc.Serializer;

public class ShortSerializer : ISerializer<Int16>
{

	public ShortSerializer() { }

	[NullableContext(1)]
	public override void Put(short value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out short value) { }

}

