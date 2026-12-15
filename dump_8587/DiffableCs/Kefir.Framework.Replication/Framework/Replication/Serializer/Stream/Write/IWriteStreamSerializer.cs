namespace Framework.Replication.Serializer.Stream.Write;

[NullableContext(1)]
public interface IWriteStreamSerializer
{

	public void Write(IData data, IStream stream) { }

}

