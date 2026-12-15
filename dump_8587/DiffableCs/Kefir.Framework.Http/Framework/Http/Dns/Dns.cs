namespace Framework.Http.Dns;

[Nullable(0)]
[NullableContext(1)]
public class Dns : IDns
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1})]
		public IDeferred<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> deferred; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <GetHostAddressesAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		[Nullable(0)]
		public IPAddress[] addresses; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass5_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass5_1() { }

		internal void <GetHostAddressesAsync>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_2
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass5_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass5_2() { }

		internal void <GetHostAddressesAsync>b__2() { }

	}

	[CompilerGenerated]
	private struct <GetHostAddressesAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1})]
		public IDeferred<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> deferred; //Field offset: 0x28
		[Nullable(0)]
		public string host; //Field offset: 0x30
		[Nullable(0)]
		public Dns <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass5_1 <>8__1; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass5_0 <>8__2; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<IPAddress[]> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly IEither<DnsError, IReadOnlyList`1<IPAddress>> _timeoutError; //Field offset: 0x0
	private readonly IActionQueue _queue; //Field offset: 0x10
	private readonly TimeSpan _timeout; //Field offset: 0x18

	private static Dns() { }

	public Dns(IActionQueue queue, TimeSpan timeout) { }

	private void Enqueue(Action command) { }

	public override IAwaiter<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> GetHostAddresses(string host) { }

	[AsyncStateMachine(typeof(<GetHostAddressesAsync>d__5))]
	private void GetHostAddressesAsync(string host, IDeferred<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> deferred) { }

}

