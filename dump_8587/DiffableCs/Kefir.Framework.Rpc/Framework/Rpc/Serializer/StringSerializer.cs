namespace Framework.Rpc.Serializer;

[Nullable(0)]
[NullableContext(1)]
public class StringSerializer : ISerializer<String>
{

	public StringSerializer() { }

	public override void Put(string value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out string value) { }

}

