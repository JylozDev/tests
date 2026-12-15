namespace Framework.Replication.Serializer.Binary.Diff;

[NullableContext(1)]
public interface IDiffBinarySerializer
{

	public bool Diff(IDataObserverNode observer, IBinaryWriteStream stream, int sinceTick) { }

}

