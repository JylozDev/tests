namespace DevToDev.Migration.Gzip;

internal class ParallelDeflateOutputStream : Stream
{
	[Flags]
	private enum TraceBits : uint
	{
		None = 0,
		NotUsed1 = 1,
		EmitLock = 2,
		EmitEnter = 4,
		EmitBegin = 8,
		EmitDone = 16,
		EmitSkip = 32,
		EmitAll = 58,
		Flush = 64,
		Lifecycle = 128,
		Session = 256,
		Synch = 512,
		Instance = 1024,
		Compress = 2048,
		Write = 4096,
		WriteEnter = 8192,
		WriteTake = 16384,
		All = 4294967295,
	}

	private static readonly int IO_BUFFER_SIZE_DEFAULT; //Field offset: 0x0
	private static readonly int BufferPairsPerCore; //Field offset: 0x4
	private List<WorkItem> _pool; //Field offset: 0x28
	private readonly bool _leaveOpen; //Field offset: 0x30
	private bool emitting; //Field offset: 0x31
	private Stream _outStream; //Field offset: 0x38
	private int _maxBufferPairs; //Field offset: 0x40
	private int _bufferSize; //Field offset: 0x44
	private AutoResetEvent _newlyCompressedBlob; //Field offset: 0x48
	private readonly object _outputLock; //Field offset: 0x50
	private bool _isClosed; //Field offset: 0x58
	private bool _firstWriteDone; //Field offset: 0x59
	private int _currentlyFilling; //Field offset: 0x5C
	private int _lastFilled; //Field offset: 0x60
	private int _lastWritten; //Field offset: 0x64
	private int _latestCompressed; //Field offset: 0x68
	private CRC32 _runningCrc; //Field offset: 0x70
	private readonly object _latestLock; //Field offset: 0x78
	private Queue<Int32> _toWrite; //Field offset: 0x80
	private Queue<Int32> _toFill; //Field offset: 0x88
	private readonly CompressionLevel _compressLevel; //Field offset: 0x90
	private Exception _pendingException; //Field offset: 0x98
	private bool _handlingException; //Field offset: 0xA0
	private readonly object _eLock; //Field offset: 0xA8
	private readonly TraceBits _DesiredTrace; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CompressionStrategy <Strategy>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private int <Crc32>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private long <BytesProcessed>k__BackingField; //Field offset: 0xC0

	public int BufferSize
	{
		 get { } //Length: 4
		 set { } //Length: 130
	}

	public private long BytesProcessed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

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
		 get { } //Length: 42
	}

	public private int Crc32
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public virtual long Length
	{
		 get { } //Length: 62
	}

	public int MaxBufferPairs
	{
		 get { } //Length: 4
		 set { } //Length: 127
	}

	public virtual long Position
	{
		 get { } //Length: 42
		 set { } //Length: 62
	}

	public CompressionStrategy Strategy
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	private static ParallelDeflateOutputStream() { }

	public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, CompressionStrategy strategy, bool leaveOpen) { }

	public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, bool leaveOpen) { }

	public ParallelDeflateOutputStream(Stream stream) { }

	public ParallelDeflateOutputStream(Stream stream, CompressionLevel level) { }

	public ParallelDeflateOutputStream(Stream stream, bool leaveOpen) { }

	private void _DeflateOne(object wi) { }

	private void _Flush(bool lastInput) { }

	private void _FlushFinish() { }

	private void _InitializePoolOfWorkItems() { }

	public virtual void Close() { }

	private bool DeflateOneSegment(WorkItem workitem) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	private void EmitPendingBuffers(bool doAll, bool mustWait) { }

	public virtual void Flush() { }

	public int get_BufferSize() { }

	[CompilerGenerated]
	public long get_BytesProcessed() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	[CompilerGenerated]
	public int get_Crc32() { }

	public virtual long get_Length() { }

	public int get_MaxBufferPairs() { }

	public virtual long get_Position() { }

	[CompilerGenerated]
	public CompressionStrategy get_Strategy() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public void Reset(Stream stream) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public void set_BufferSize(int value) { }

	[CompilerGenerated]
	private void set_BytesProcessed(long value) { }

	[CompilerGenerated]
	private void set_Crc32(int value) { }

	public void set_MaxBufferPairs(int value) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	[Conditional("Trace")]
	private void TraceOutput(TraceBits bits, string format, Object[] varParams) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

