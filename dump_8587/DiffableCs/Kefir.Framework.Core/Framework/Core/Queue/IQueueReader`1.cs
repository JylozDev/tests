namespace Framework.Core.Queue;

[NullableContext(1)]
public interface IQueueReader
{

	public bool TryDequeue(out T item) { }

}

