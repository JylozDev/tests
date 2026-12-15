namespace Framework.Rpc.Serializer;

public class FloatSerializer : ISerializer<Single>
{

	public FloatSerializer() { }

	[NullableContext(1)]
	public override void Put(float value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out float value) { }

}

