namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class BackpressureMonitor : IDisposable
{
	[CompilerGenerated]
	private struct <DoWorkAsync>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackpressureMonitor <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal const int MaxDownsamples = 10; //Field offset: 0x0
	private const int CheckIntervalInSeconds = 10; //Field offset: 0x0
	private const int RecentThresholdInSeconds = 2; //Field offset: 0x0
	private static readonly long RecencyThresholdTicks; //Field offset: 0x0
	private static readonly long CheckIntervalTicks; //Field offset: 0x8
	[Nullable(2)]
	private readonly IDiagnosticLogger _logger; //Field offset: 0x10
	private readonly ISystemClock _clock; //Field offset: 0x18
	private long _lastQueueOverflow; //Field offset: 0x20
	private long _lastRateLimitEvent; //Field offset: 0x28
	private int _downsampleLevel; //Field offset: 0x30
	private readonly CancellationTokenSource _cts; //Field offset: 0x38
	private readonly Task _workerTask; //Field offset: 0x40

	public double DownsampleFactor
	{
		 get { } //Length: 53
	}

	internal int DownsampleLevel
	{
		internal get { } //Length: 22
	}

	internal bool IsHealthy
	{
		internal get { } //Length: 377
	}

	internal long LastQueueOverflowTicks
	{
		internal get { } //Length: 11
	}

	internal long LastRateLimitEventTicks
	{
		internal get { } //Length: 11
	}

	private static BackpressureMonitor() { }

	[NullableContext(2)]
	public BackpressureMonitor(IDiagnosticLogger logger, ISystemClock clock = null, bool enablePeriodicHealthCheck = true) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private Task <.ctor>b__18_0() { }

	public override void Dispose() { }

	internal void DoHealthCheck() { }

	[AsyncStateMachine(typeof(<DoWorkAsync>d__25))]
	private Task DoWorkAsync(CancellationToken cancellationToken) { }

	public double get_DownsampleFactor() { }

	internal int get_DownsampleLevel() { }

	internal bool get_IsHealthy() { }

	internal long get_LastQueueOverflowTicks() { }

	internal long get_LastRateLimitEventTicks() { }

	internal void IncrementDownsampleLevel() { }

	public void RecordQueueOverflow() { }

	public void RecordRateLimitHit(DateTimeOffset when) { }

	internal void SetDownsampleLevel(int level) { }

}

