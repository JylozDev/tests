namespace Framework.Utility.ProfilerConsumer;

[Nullable(0)]
[NullableContext(1)]
public class SinkProfilerConsumer : IProfilerConsumer
{
	[CompilerGenerated]
	private struct <Write>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SinkProfilerConsumer <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IMemoryOwner<Byte> message; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly AppInfo _appInfo; //Field offset: 0x10
	private readonly ISink _sink; //Field offset: 0x18
	private readonly IProfilerFormatter _formatter; //Field offset: 0x20

	public SinkProfilerConsumer(AppInfo appInfo, ISink sink, IProfilerFormatter formatter) { }

	public override void Consume(IProfilerEvent profilerEvent) { }

	[AsyncStateMachine(typeof(<Write>d__5))]
	private void Write(IMemoryOwner<Byte> message) { }

}

