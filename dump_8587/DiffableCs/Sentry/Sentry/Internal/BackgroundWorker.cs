namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class BackgroundWorker : IBackgroundWorker, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public TaskCompletionSource<Boolean> completionSource; //Field offset: 0x10
		public int counter; //Field offset: 0x18
		public int depth; //Field offset: 0x1C
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20

		public <>c__DisplayClass23_0() { }

		internal void <DoFlushAsync>b__0() { }

		internal void <DoFlushAsync>g__EventFlushedCallback|1(object _, EventArgs __) { }

	}

	[CompilerGenerated]
	private struct <DoFlushAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass23_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoWorkAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private CancellationTokenSource <shutdownTimeout>5__2; //Field offset: 0x28
		private bool <shutdownRequested>5__3; //Field offset: 0x30
		[Nullable(0)]
		private Envelope <envelope>5__4; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		private Nullable<SentryId> <eventId>5__5; //Field offset: 0x50
		[Nullable(0)]
		private Envelope <_>5__6; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		public TimeSpan timeout; //Field offset: 0x28
		[Nullable(0)]
		private CancellationTokenSource <timeoutSource>5__2; //Field offset: 0x30
		[Nullable(0)]
		private CancellationTokenSource <timeoutWithShutdown>5__3; //Field offset: 0x38
		[Nullable(0)]
		private object <>7__wrap3; //Field offset: 0x40
		private int <>7__wrap4; //Field offset: 0x48
		[Nullable(0)]
		private Stopwatch <stopwatch>5__6; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendFinalClientReportAsync>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private Envelope <envelope>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ITransport _transport; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	[Nullable(2)]
	private readonly BackpressureMonitor _backpressureMonitor; //Field offset: 0x20
	private readonly ConcurrentQueueLite<Envelope> _queue; //Field offset: 0x28
	private readonly int _maxItems; //Field offset: 0x30
	private readonly CancellationTokenSource _shutdownSource; //Field offset: 0x38
	private readonly SemaphoreSlim _queuedEnvelopeSemaphore; //Field offset: 0x40
	private bool _disposed; //Field offset: 0x48
	private int _currentItems; //Field offset: 0x4C
	[CompilerGenerated]
	[Nullable(2)]
	private EventHandler OnFlushObjectReceived; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Task <WorkerTask>k__BackingField; //Field offset: 0x58

	[Nullable(2)]
	internal event EventHandler OnFlushObjectReceived
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		internal remove { } //Length: 158
	}

	public override int QueuedItems
	{
		 get { } //Length: 68
	}

	internal Task WorkerTask
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public BackgroundWorker(ITransport transport, SentryOptions options, BackpressureMonitor backpressureMonitor, CancellationTokenSource shutdownSource = null, ConcurrentQueueLite<Envelope> queue = null) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void add_OnFlushObjectReceived(EventHandler value) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<DoFlushAsync>d__23))]
	private Task DoFlushAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoWorkAsync>d__21))]
	private Task DoWorkAsync() { }

	public override bool EnqueueEnvelope(Envelope envelope) { }

	public bool EnqueueEnvelope(Envelope envelope, bool process) { }

	[AsyncStateMachine(typeof(<FlushAsync>d__22))]
	public override Task FlushAsync(TimeSpan timeout) { }

	public override int get_QueuedItems() { }

	[CompilerGenerated]
	internal Task get_WorkerTask() { }

	public void ProcessQueuedItems(int count) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void remove_OnFlushObjectReceived(EventHandler value) { }

	[AsyncStateMachine(typeof(<SendFinalClientReportAsync>d__24))]
	private Task SendFinalClientReportAsync(CancellationToken cancellationToken) { }

}

