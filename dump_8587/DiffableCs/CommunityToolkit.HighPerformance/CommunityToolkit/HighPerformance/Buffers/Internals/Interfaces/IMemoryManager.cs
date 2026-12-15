namespace CommunityToolkit.HighPerformance.Buffers.Internals.Interfaces;

internal interface IMemoryManager
{

	public Memory<T> GetMemory(int offset, int length) { }

}

