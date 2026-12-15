namespace Framework.Replication.Serializer.Binary.Read;

[NullableContext(1)]
public interface IReadBinarySerializer
{

	public bool Read(IData data, IBinaryReadStream stream) { }

}

