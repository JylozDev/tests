namespace Framework.Rpc.Serializer;

public class DoubleSerializer : ISerializer<Double>
{

	public DoubleSerializer() { }

	[NullableContext(1)]
	public override void Put(double value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out double value) { }

}

