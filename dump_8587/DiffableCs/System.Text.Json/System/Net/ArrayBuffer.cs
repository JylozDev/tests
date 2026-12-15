namespace System.Net;

internal struct ArrayBuffer : IDisposable
{
	private readonly bool _usePool; //Field offset: 0x0
	private Byte[] _bytes; //Field offset: 0x8
	private int _activeStart; //Field offset: 0x10
	private int _availableStart; //Field offset: 0x14

	public int ActiveLength
	{
		 get { } //Length: 7
	}

	public Span<Byte> ActiveSpan
	{
		 get { } //Length: 174
	}

	public int AvailableLength
	{
		 get { } //Length: 29
	}

	public Memory<Byte> AvailableMemory
	{
		 get { } //Length: 91
	}

	public Span<Byte> AvailableSpan
	{
		 get { } //Length: 165
	}

	public ArrayBuffer(int initialSize, bool usePool = false) { }

	public void ClearAndReturnBuffer() { }

	public void Commit(int byteCount) { }

	public override void Dispose() { }

	public void EnsureAvailableSpace(int byteCount) { }

	private void EnsureAvailableSpaceCore(int byteCount) { }

	public int get_ActiveLength() { }

	public Span<Byte> get_ActiveSpan() { }

	public int get_AvailableLength() { }

	public Memory<Byte> get_AvailableMemory() { }

	public Span<Byte> get_AvailableSpan() { }

	private void ReturnBufferIfPooled(Byte[] buffer) { }

}

