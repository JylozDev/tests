namespace Framework.Rpc.Serializer;

public class LongSerializer : ISerializer<Int64>
{

	public LongSerializer() { }

	[NullableContext(1)]
	public override void Put(long value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out long value) { }

}

