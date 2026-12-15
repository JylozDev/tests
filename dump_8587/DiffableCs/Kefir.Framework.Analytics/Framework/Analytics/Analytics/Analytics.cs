namespace Framework.Analytics.Analytics;

[Nullable(0)]
[NullableContext(1)]
public class Analytics : IAnalytics
{
	[CompilerGenerated]
	private struct <Write>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Analytics <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ArrayPoolBufferWriter<Byte> buffer; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _bufferCapacity = 1400; //Field offset: 0x0
	private readonly AppInfo _appInfo; //Field offset: 0x10
	private readonly ISink _sink; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public Analytics(AppInfo appInfo, ISink sink, INow now) { }

	public override void Send(T request) { }

	[AsyncStateMachine(typeof(<Write>d__6))]
	private void Write(ArrayPoolBufferWriter<Byte> buffer) { }

}

