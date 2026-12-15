namespace Framework.Http.Ping;

[Nullable(0)]
[NullableContext(1)]
public class Ping : IPing
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDeferred<IEither`2<PingError, Int64>> deferred; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		[Nullable(0)]
		public PingReply pingReply; //Field offset: 0x10
		public IPStatus status; //Field offset: 0x18
		[Nullable(0)]
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass4_1() { }

		internal void <GetPingAsync>b__0() { }

		internal void <GetPingAsync>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_2
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass4_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass4_2() { }

		internal void <GetPingAsync>b__2() { }

	}

	[CompilerGenerated]
	private struct <GetPingAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDeferred<IEither`2<PingError, Int64>> deferred; //Field offset: 0x28
		[Nullable(0)]
		public IPAddress address; //Field offset: 0x30
		[Nullable(0)]
		public Ping <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass4_1 <>8__1; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass4_0 <>8__2; //Field offset: 0x48
		[Nullable(0)]
		private Ping <ping>5__2; //Field offset: 0x50
		[Nullable(0)]
		private ConfiguredTaskAwaiter<PingReply> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IActionQueue _queue; //Field offset: 0x10
	private readonly TimeSpan _timeout; //Field offset: 0x18

	public Ping(IActionQueue queue, TimeSpan timeout) { }

	private void Enqueue(Action command) { }

	public override IAwaiter<IEither`2<PingError, Int64>> GetPing(IPAddress address) { }

	[AsyncStateMachine(typeof(<GetPingAsync>d__4))]
	private void GetPingAsync(IPAddress address, IDeferred<IEither`2<PingError, Int64>> deferred) { }

}

