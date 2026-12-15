namespace Framework.UnityHttp.Dns;

public class UnityDns : IDns
{
	[CompilerGenerated]
	private struct <GetHostAddresses>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1})]
		public AsyncBuilder<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> <>t__builder; //Field offset: 0x8
		public string host; //Field offset: 0x10
		public UnityDns <>4__this; //Field offset: 0x18
		private TaskAwaiter<IPAddress[]> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private static readonly IEither<DnsError, IReadOnlyList`1<IPAddress>> _timeoutError; //Field offset: 0x0
	private readonly TimeSpan _timeout; //Field offset: 0x10

	private static UnityDns() { }

	public UnityDns(TimeSpan timeout) { }

	[AsyncStateMachine(typeof(<GetHostAddresses>d__3))]
	[NullableContext(1)]
	public override IAwaiter<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> GetHostAddresses(string host) { }

}

