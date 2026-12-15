namespace ZstdNet;

public class CompressionStream : Stream
{
	[CompilerGenerated]
	private struct <FlushCompressStreamAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CompressionStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public ZSTD_EndDirective directive; //Field offset: 0x30
		private ZSTD_Buffer <input>5__2; //Field offset: 0x38
		private ZSTD_Buffer <output>5__3; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteInternalAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ReadOnlyMemory<Byte> buffer; //Field offset: 0x20
		public CompressionStream <>4__this; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ZSTD_Buffer <input>5__2; //Field offset: 0x40
		private ZSTD_Buffer <output>5__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Stream innerStream; //Field offset: 0x28
	private readonly Byte[] outputBuffer; //Field offset: 0x30
	private readonly int bufferSize; //Field offset: 0x38
	private IntPtr cStream; //Field offset: 0x40
	private UIntPtr pos; //Field offset: 0x48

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

	public CompressionStream(Stream stream) { }

	public CompressionStream(Stream stream, int bufferSize) { }

	public CompressionStream(Stream stream, CompressionOptions options, int bufferSize = 0) { }

	private UIntPtr Compress(ReadOnlySpan<Byte> buffer, ref ZSTD_Buffer output, ref ZSTD_Buffer input, ZSTD_EndDirective directive) { }

	protected virtual void Dispose(bool disposing) { }

	private void EnsureNotDisposed() { }

	private void EnsureParamsValid(Byte[] buffer, int offset, int count) { }

	protected virtual void Finalize() { }

	public virtual void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	private void FlushCompressStream(ZSTD_EndDirective directive) { }

	[AsyncStateMachine(typeof(<FlushCompressStreamAsync>d__30))]
	private Task FlushCompressStreamAsync(ZSTD_EndDirective directive, CancellationToken cancellationToken) { }

	private void FlushOutputBuffer(ReadOnlySpan<Byte> outputSpan) { }

	private Task FlushOutputBufferAsync(ref ZSTD_Buffer output, CancellationToken cancellationToken) { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	private void WriteInternal(ReadOnlySpan<Byte> buffer) { }

	[AsyncStateMachine(typeof(<WriteInternalAsync>d__11))]
	private Task WriteInternalAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken) { }

}

