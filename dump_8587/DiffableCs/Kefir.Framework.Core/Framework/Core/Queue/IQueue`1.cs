namespace Framework.Core.Queue;

[NullableContext(2)]
public interface IQueue : IQueueWriter<T>, IQueueReader<T>
{

}

