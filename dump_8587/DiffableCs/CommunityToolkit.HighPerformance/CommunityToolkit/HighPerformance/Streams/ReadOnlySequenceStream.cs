namespace CommunityToolkit.HighPerformance.Streams;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ReadOnlySequenceStream : Stream
{
	[CompilerGenerated]
	private struct <<CopyToAsync>g__CoreCopyToAsync|16_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ReadOnlySequenceStream <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Stream destination; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private Enumerator<Byte> <>7__wrap1; //Field offset: 0x38
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private readonly ReadOnlySequence<Byte> source; //Field offset: 0x28
	private long position; //Field offset: 0x40
	private bool disposed; //Field offset: 0x48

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
		 get { } //Length: 3
	}

	public virtual long Length
	{
		 get { } //Length: 104
	}

	public virtual long Position
	{
		 get { } //Length: 26
		 set { } //Length: 134
	}

	[NullableContext(0)]
	public ReadOnlySequenceStream(ReadOnlySequence<Byte> source) { }

	[AsyncStateMachine(typeof(<<CopyToAsync>g__CoreCopyToAsync|16_0>d))]
	[CompilerGenerated]
	private Task <CopyToAsync>g__CoreCopyToAsync|16_0(Stream destination, CancellationToken cancellationToken) { }

	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	[NullableContext(0)]
	public static Stream Create(ReadOnlySequence<Byte> sequence) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	[NullableContext(2)]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual int ReadByte() { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	[NullableContext(2)]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual void WriteByte(byte value) { }

}

