namespace CommunityToolkit.HighPerformance.Streams;

internal class MemoryStream : Stream
{
	private readonly bool isReadOnly; //Field offset: 0x0
	private TSource source; //Field offset: 0x0
	private int position; //Field offset: 0x0
	private bool disposed; //Field offset: 0x0

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 17
	}

	public virtual long Length
	{
		 get { } //Length: 42
	}

	public virtual long Position
	{
		 get { } //Length: 42
		 set { } //Length: 59
	}

	public MemoryStream`1(TSource source, bool isReadOnly) { }

	[NullableContext(1)]
	public virtual void CopyTo(Stream destination, int bufferSize) { }

	[NullableContext(1)]
	public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void Flush() { }

	[NullableContext(1)]
	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Span<Byte> buffer) { }

	[NullableContext(2)]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[NullableContext(1)]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	public virtual int ReadByte() { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(ReadOnlySpan<Byte> buffer) { }

	[NullableContext(2)]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[NullableContext(1)]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual void WriteByte(byte value) { }

}

