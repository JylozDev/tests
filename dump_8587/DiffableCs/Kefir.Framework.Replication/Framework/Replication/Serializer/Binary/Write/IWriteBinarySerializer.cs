namespace Framework.Replication.Serializer.Binary.Write;

[NullableContext(1)]
public interface IWriteBinarySerializer
{

	public void Write(IData data, IBinaryWriteStream stream) { }

}

