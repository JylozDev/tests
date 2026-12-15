namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : IBufferWriter<Byte>, IDisposable
{
	private const int MinimumBufferSize = 256; //Field offset: 0x0
	public const int MaximumBufferSize = 2147483591; //Field offset: 0x0
	private Byte[] _rentedBuffer; //Field offset: 0x10
	private int _index; //Field offset: 0x18

	public int Capacity
	{
		 get { } //Length: 26
	}

	public int FreeCapacity
	{
		 get { } //Length: 29
	}

	public int WrittenCount
	{
		 get { } //Length: 4
	}

	public ReadOnlyMemory<Byte> WrittenMemory
	{
		 get { } //Length: 144
	}

	private PooledByteBufferWriter() { }

	public PooledByteBufferWriter(int initialCapacity) { }

	public override void Advance(int count) { }

	private void CheckAndResizeBuffer(int sizeHint) { }

	public void Clear() { }

	public void ClearAndReturnBuffers() { }

	private void ClearHelper() { }

	public static PooledByteBufferWriter CreateEmptyInstanceForCaching() { }

	public override void Dispose() { }

	public int get_Capacity() { }

	public int get_FreeCapacity() { }

	public int get_WrittenCount() { }

	public ReadOnlyMemory<Byte> get_WrittenMemory() { }

	public override Memory<Byte> GetMemory(int sizeHint = 256) { }

	public override Span<Byte> GetSpan(int sizeHint = 256) { }

	public void InitializeEmptyInstance(int initialCapacity) { }

	internal void WriteToStream(Stream destination) { }

	internal Task WriteToStreamAsync(Stream destination, CancellationToken cancellationToken) { }

}

