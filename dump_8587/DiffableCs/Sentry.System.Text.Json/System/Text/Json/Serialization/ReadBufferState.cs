namespace System.Text.Json.Serialization;

internal struct ReadBufferState : IDisposable
{
	[CompilerGenerated]
	private struct <ReadFromStreamAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<ReadBufferState> <>t__builder; //Field offset: 0x8
		public ReadBufferState <>4__this; //Field offset: 0x48
		public bool fillBuffer; //Field offset: 0x68
		public Stream utf8Json; //Field offset: 0x70
		public CancellationToken cancellationToken; //Field offset: 0x78
		private ReadBufferState <bufferState>5__2; //Field offset: 0x80
		private int <minBufferCount>5__3; //Field offset: 0xA0
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0xA8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int UnsuccessfulReadCountThreshold = 5; //Field offset: 0x0
	private Byte[] _buffer; //Field offset: 0x0
	private byte _offset; //Field offset: 0x8
	private int _count; //Field offset: 0xC
	private int _maxCount; //Field offset: 0x10
	private bool _isFirstBlock; //Field offset: 0x14
	private bool _isFinalBlock; //Field offset: 0x15
	private int _unsuccessfulReadCount; //Field offset: 0x18

	public ReadOnlySpan<Byte> Bytes
	{
		 get { } //Length: 232
	}

	public bool IsFinalBlock
	{
		 get { } //Length: 5
	}

	public ReadBufferState(int initialBufferSize) { }

	public void AdvanceBuffer(int bytesConsumed) { }

	public override void Dispose() { }

	public ReadOnlySpan<Byte> get_Bytes() { }

	public bool get_IsFinalBlock() { }

	private void ProcessReadBytes() { }

	public void ReadFromStream(Stream utf8Json) { }

	[AsyncStateMachine(typeof(<ReadFromStreamAsync>d__13))]
	[IsReadOnly]
	public ValueTask<ReadBufferState> ReadFromStreamAsync(Stream utf8Json, CancellationToken cancellationToken, bool fillBuffer = true) { }

}

