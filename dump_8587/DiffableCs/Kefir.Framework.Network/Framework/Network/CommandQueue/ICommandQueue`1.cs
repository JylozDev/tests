namespace Framework.Network.CommandQueue;

public interface ICommandQueue : IQueueWriter<T>
{

	public void Close() { }

	public void Execute(long ts) { }

	public void Open() { }

}

