namespace Framework.Utility.Sink;

public class UdpSink : ISink, IDisposable
{
	[CompilerGenerated]
	private struct <Write>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public UdpSink <>4__this; //Field offset: 0x28
		public ReadOnlyMemory<Byte> message; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private readonly Socket _socket; //Field offset: 0x10

	[NullableContext(1)]
	public UdpSink(EndPoint endPoint) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<Write>d__2))]
	public override ValueTask Write(ReadOnlyMemory<Byte> message) { }

}

