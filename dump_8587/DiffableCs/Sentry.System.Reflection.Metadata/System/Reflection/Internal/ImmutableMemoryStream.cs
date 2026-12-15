namespace System.Reflection.Internal;

internal sealed class ImmutableMemoryStream : Stream
{
	private readonly ImmutableArray<Byte> _array; //Field offset: 0x28
	private int _position; //Field offset: 0x30

	public virtual bool CanRead
	{
		 get { } //Length: 3
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 3
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 3
	}

	public virtual long Length
	{
		 get { } //Length: 104
	}

	public virtual long Position
	{
		 get { } //Length: 5
		 set { } //Length: 211
	}

	internal ImmutableMemoryStream(ImmutableArray<Byte> array) { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public ImmutableArray<Byte> GetBuffer() { }

	[NullableContext(1)]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	[NullableContext(1)]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

