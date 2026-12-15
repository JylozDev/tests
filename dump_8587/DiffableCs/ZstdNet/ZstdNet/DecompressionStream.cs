namespace ZstdNet;

public class DecompressionStream : Stream
{
	[CompilerGenerated]
	private struct <ReadInternalAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public DecompressionStream <>4__this; //Field offset: 0x20
		public Memory<Byte> buffer; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ZSTD_Buffer <input>5__2; //Field offset: 0x40
		private ZSTD_Buffer <output>5__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Stream innerStream; //Field offset: 0x28
	private readonly Byte[] inputBuffer; //Field offset: 0x30
	private readonly int bufferSize; //Field offset: 0x38
	private IntPtr dStream; //Field offset: 0x40
	private UIntPtr pos; //Field offset: 0x48
	private UIntPtr size; //Field offset: 0x50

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
		 get { } //Length: 62
	}

	public virtual long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public DecompressionStream(Stream stream) { }

	public DecompressionStream(Stream stream, int bufferSize) { }

	public DecompressionStream(Stream stream, DecompressionOptions options, int bufferSize = 0) { }

	private void Decompress(Span<Byte> buffer, ref ZSTD_Buffer output, ref ZSTD_Buffer input) { }

	protected virtual void Dispose(bool disposing) { }

	private void EnsureNotDisposed() { }

	private void EnsureParamsValid(Byte[] buffer, int offset, int count) { }

	private int FillInputBuffer(Span<Byte> inputSpan, ref ZSTD_Buffer input) { }

	protected virtual void Finalize() { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	private int ReadInternal(Span<Byte> buffer) { }

	[AsyncStateMachine(typeof(<ReadInternalAsync>d__12))]
	private Task<Int32> ReadInternalAsync(Memory<Byte> buffer, CancellationToken cancellationToken) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

