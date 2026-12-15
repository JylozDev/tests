namespace CommunityToolkit.HighPerformance.Buffers;

[NullableContext(2)]
public interface IBuffer : IBufferWriter<T>
{

	public int Capacity
	{
		 get { } //Length: 0
	}

	public int FreeCapacity
	{
		 get { } //Length: 0
	}

	public int WrittenCount
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlyMemory<T> WrittenMemory
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan<T> WrittenSpan
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public int get_Capacity() { }

	public int get_FreeCapacity() { }

	public int get_WrittenCount() { }

	public ReadOnlyMemory<T> get_WrittenMemory() { }

	public ReadOnlySpan<T> get_WrittenSpan() { }

}

