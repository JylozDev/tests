namespace Framework.Rpc.Serializer;

[NullableContext(1)]
public interface ISerializer
{

	public void Put(T value, IBinaryWriteStream stream) { }

	public bool TryGet(IBinaryReadStream stream, out T value) { }

}

