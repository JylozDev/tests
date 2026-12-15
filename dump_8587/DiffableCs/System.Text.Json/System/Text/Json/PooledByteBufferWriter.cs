namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : PipeWriter, IDisposable
{
	private ArrayBuffer _buffer; //Field offset: 0x10

	public virtual long UnflushedBytes
	{
		 get { } //Length: 22
	}

	public ReadOnlySpan<Byte> WrittenSpan
	{
		 get { } //Length: 113
	}

	public PooledByteBufferWriter(int initialCapacity) { }

	public virtual void Advance(int count) { }

	public void ClearAndReturnBuffers() { }

	public static PooledByteBufferWriter CreateEmptyInstanceForCaching() { }

	public override void Dispose() { }

	public virtual long get_UnflushedBytes() { }

	public ReadOnlySpan<Byte> get_WrittenSpan() { }

	public virtual Memory<Byte> GetMemory(int sizeHint = 256) { }

	public virtual Span<Byte> GetSpan(int sizeHint = 256) { }

	public void InitializeEmptyInstance(int initialCapacity) { }

}

