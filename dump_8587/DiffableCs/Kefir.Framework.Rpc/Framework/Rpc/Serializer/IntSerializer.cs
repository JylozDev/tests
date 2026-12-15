namespace Framework.Rpc.Serializer;

public class IntSerializer : ISerializer<Int32>
{

	public IntSerializer() { }

	[NullableContext(1)]
	public override void Put(int value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out int value) { }

}

