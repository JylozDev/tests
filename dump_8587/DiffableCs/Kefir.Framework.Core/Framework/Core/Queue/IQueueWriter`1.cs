namespace Framework.Core.Queue;

[NullableContext(1)]
public interface IQueueWriter
{

	public void Enqueue(T item) { }

}

