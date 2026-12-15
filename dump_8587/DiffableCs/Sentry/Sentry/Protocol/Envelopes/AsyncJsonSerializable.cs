namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
internal sealed class AsyncJsonSerializable : ISerializable
{
	[CompilerGenerated]
	private sealed class <>c__3
	{
		[Nullable(0)]
		public static readonly <>c__3<T> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 0})]
		public static Func<Task`1<T>, ISentryJsonSerializable> <>9__3_0; //Field offset: 0x0

		private static <>c__3`1() { }

		public <>c__3`1() { }

		[NullableContext(0)]
		internal ISentryJsonSerializable <CreateFrom>b__3_0(Task<T> t) { }

	}

	[CompilerGenerated]
	private struct <SerializeAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AsyncJsonSerializable <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<ISentryJsonSerializable> <>u__1; //Field offset: 0x40
		private ConfiguredAsyncDisposable <>7__wrap1; //Field offset: 0x50
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x60
		private int <>7__wrap3; //Field offset: 0x68
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x70
		private ConfiguredValueTaskAwaiter <>u__3; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly Task<ISentryJsonSerializable> <Source>k__BackingField; //Field offset: 0x10

	public Task<ISentryJsonSerializable> Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private AsyncJsonSerializable(Task<ISentryJsonSerializable> source) { }

	public static AsyncJsonSerializable CreateFrom(Task<T> source) { }

	[CompilerGenerated]
	public Task<ISentryJsonSerializable> get_Source() { }

	public override void Serialize(Stream stream, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__5))]
	public override Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

}

