namespace Framework.UnityHttp.Ping;

[Nullable(0)]
[NullableContext(1)]
public class UnityPing : IPing
{
	[CompilerGenerated]
	private struct <GetPing>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncBuilder<IEither`2<PingError, Int64>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IPAddress address; //Field offset: 0x10
		[Nullable(0)]
		public UnityPing <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Ping <ping>5__2; //Field offset: 0x20
		private double <deadline>5__3; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly IEither<PingError, Int64> _timeoutError; //Field offset: 0x0
	private static readonly IEither<PingError, Int64> _unknownError; //Field offset: 0x8
	private readonly TimeSpan _timeout; //Field offset: 0x10

	private static UnityPing() { }

	public UnityPing(TimeSpan timeout) { }

	[AsyncStateMachine(typeof(<GetPing>d__4))]
	public override IAwaiter<IEither`2<PingError, Int64>> GetPing(IPAddress address) { }

}

