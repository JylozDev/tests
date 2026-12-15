namespace Framework.Replication.Serializer.Value.Read;

[NullableContext(1)]
public interface IReadValueSerializer
{

	public bool Read(IData data, IValue value) { }

}

