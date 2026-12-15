namespace System.Threading.Tasks.Sources;

[Nullable(0)]
[NullableContext(1)]
internal struct ManualResetValueTaskSourceCore
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TResult> <>9; //Field offset: 0x0
		public static SendOrPostCallback <>9__19_0; //Field offset: 0x0
		public static ContextCallback <>9__21_0; //Field offset: 0x0
		public static SendOrPostCallback <>9__22_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <InvokeContinuation>b__22_0(object s) { }

		internal void <OnCompleted>b__19_0(object s) { }

		internal void <SignalCompletion>b__21_0(object s) { }

	}

	private Action<Object> _continuation; //Field offset: 0x0
	private object _continuationState; //Field offset: 0x0
	private ExecutionContext _executionContext; //Field offset: 0x0
	private object _capturedContext; //Field offset: 0x0
	private bool _completed; //Field offset: 0x0
	private TResult _result; //Field offset: 0x0
	private ExceptionDispatchInfo _error; //Field offset: 0x0
	private short _version; //Field offset: 0x0
	[CompilerGenerated]
	private bool <RunContinuationsAsynchronously>k__BackingField; //Field offset: 0x0

	public bool RunContinuationsAsynchronously
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public short Version
	{
		 get { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_RunContinuationsAsynchronously() { }

	public short get_Version() { }

	public TResult GetResult(short token) { }

	public ValueTaskSourceStatus GetStatus(short token) { }

	private void InvokeContinuation() { }

	[NullableContext(2)]
	public void OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

	public void Reset() { }

	[CompilerGenerated]
	public void set_RunContinuationsAsynchronously(bool value) { }

	public void SetException(Exception error) { }

	public void SetResult(TResult result) { }

	private void SignalCompletion() { }

	private void ValidateToken(short token) { }

}

