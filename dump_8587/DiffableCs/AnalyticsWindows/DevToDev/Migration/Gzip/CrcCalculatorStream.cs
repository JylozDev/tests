namespace DevToDev.Migration.Gzip;

internal class CrcCalculatorStream : Stream, IDisposable
{
	private static readonly long UnsetLengthLimit; //Field offset: 0x0
	private readonly CRC32 _Crc32; //Field offset: 0x28
	internal Stream _innerStream; //Field offset: 0x30
	private readonly long _lengthLimit; //Field offset: 0x38
	[CompilerGenerated]
	private bool <LeaveOpen>k__BackingField; //Field offset: 0x40

	public virtual bool CanRead
	{
		 get { } //Length: 42
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 3
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 42
	}

	public int Crc
	{
		 get { } //Length: 28
	}

	public bool LeaveOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public virtual long Length
	{
		 get { } //Length: 147
	}

	public virtual long Position
	{
		 get { } //Length: 27
		 set { } //Length: 62
	}

	public long TotalBytesSlurped
	{
		 get { } //Length: 27
	}

	private static CrcCalculatorStream() { }

	private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32) { }

	public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32) { }

	public CrcCalculatorStream(Stream stream) { }

	public CrcCalculatorStream(Stream stream, long length) { }

	public CrcCalculatorStream(Stream stream, bool leaveOpen) { }

	public CrcCalculatorStream(Stream stream, long length, bool leaveOpen) { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public int get_Crc() { }

	[CompilerGenerated]
	public bool get_LeaveOpen() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public long get_TotalBytesSlurped() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	[CompilerGenerated]
	public void set_LeaveOpen(bool value) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	private override void System.IDisposable.Dispose() { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

