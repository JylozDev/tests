namespace DevToDev.Core.Internal.Networks.Internal;

internal sealed class Request : IRequest
{
	[CompilerGenerated]
	private struct <Send>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public Request <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Response> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IPlatformHttpRequest platformHttpRequest; //Field offset: 0x10

	public Request(IPlatformHttpRequest platformHttpRequest) { }

	[AsyncStateMachine(typeof(<Send>d__2))]
	public override Task<Response> Send() { }

}

