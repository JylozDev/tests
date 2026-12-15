namespace Framework.Rpc.Serializer;

public class BoolSerializer : ISerializer<Boolean>
{

	public BoolSerializer() { }

	[NullableContext(1)]
	public override void Put(bool value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out bool value) { }

}

