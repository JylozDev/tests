namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal struct WriteStack
{
	[CompilerGenerated]
	private struct <<DisposePendingDisposablesOnExceptionAsync>g__DisposeFrame|32_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<Exception> <>t__builder; //Field offset: 0x8
		public IEnumerator collectionEnumerator; //Field offset: 0x30
		public IAsyncDisposable asyncDisposable; //Field offset: 0x38
		public Exception exception; //Field offset: 0x40
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DisposeCompletedAsyncDisposables>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WriteStack <>4__this; //Field offset: 0x28
		private Exception <exception>5__2; //Field offset: 0xF8
		private Enumerator<IAsyncDisposable> <>7__wrap2; //Field offset: 0x100
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x118

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DisposePendingDisposablesOnExceptionAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WriteStack <>4__this; //Field offset: 0x28
		private int <stackSize>5__2; //Field offset: 0xF8
		private ConfiguredValueTaskAwaiter<Exception> <>u__1; //Field offset: 0x100
		private int <i>5__3; //Field offset: 0x118

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public WriteStackFrame Current; //Field offset: 0x0
	private WriteStackFrame[] _stack; //Field offset: 0x68
	private int _count; //Field offset: 0x70
	private int _continuationCount; //Field offset: 0x74
	private byte _indexOffset; //Field offset: 0x78
	public CancellationToken CancellationToken; //Field offset: 0x80
	public bool SuppressFlush; //Field offset: 0x88
	public Task PendingTask; //Field offset: 0x90
	public List<IAsyncDisposable> CompletedAsyncDisposables; //Field offset: 0x98
	public int FlushThreshold; //Field offset: 0xA0
	public ReferenceResolver ReferenceResolver; //Field offset: 0xA8
	public bool SupportContinuation; //Field offset: 0xB0
	public bool SupportAsync; //Field offset: 0xB1
	public string NewReferenceId; //Field offset: 0xB8
	public object PolymorphicTypeDiscriminator; //Field offset: 0xC0
	public PolymorphicTypeResolver PolymorphicTypeResolver; //Field offset: 0xC8

	public bool CurrentContainsMetadata
	{
		[IsReadOnly]
		 get { } //Length: 25
	}

	public int CurrentDepth
	{
		[IsReadOnly]
		 get { } //Length: 4
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string DebuggerDisplay
	{
		private get { } //Length: 286
	}

	public bool IsContinuation
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public WriteStackFrame Parent
	{
		[IsReadOnly]
		 get { } //Length: 59
	}

	[CompilerGenerated]
	internal static void <DisposePendingDisposablesOnException>g__DisposeFrame|31_0(IEnumerator collectionEnumerator, ref Exception exception) { }

	[AsyncStateMachine(typeof(<<DisposePendingDisposablesOnExceptionAsync>g__DisposeFrame|32_0>d))]
	[CompilerGenerated]
	internal static ValueTask<Exception> <DisposePendingDisposablesOnExceptionAsync>g__DisposeFrame|32_0(IEnumerator collectionEnumerator, IAsyncDisposable asyncDisposable, Exception exception) { }

	[CompilerGenerated]
	internal static void <PropertyPath>g__AppendPropertyName|33_1(StringBuilder sb, string propertyName) { }

	[CompilerGenerated]
	internal static void <PropertyPath>g__AppendStackFrame|33_0(StringBuilder sb, ref WriteStackFrame frame) { }

	public void AddCompletedAsyncDisposable(IAsyncDisposable asyncDisposable) { }

	[AsyncStateMachine(typeof(<DisposeCompletedAsyncDisposables>d__30))]
	public ValueTask DisposeCompletedAsyncDisposables() { }

	public void DisposePendingDisposablesOnException() { }

	[AsyncStateMachine(typeof(<DisposePendingDisposablesOnExceptionAsync>d__32))]
	public ValueTask DisposePendingDisposablesOnExceptionAsync() { }

	private void EnsurePushCapacity() { }

	[IsReadOnly]
	public bool get_CurrentContainsMetadata() { }

	[IsReadOnly]
	public int get_CurrentDepth() { }

	private string get_DebuggerDisplay() { }

	[IsReadOnly]
	public bool get_IsContinuation() { }

	[IsReadOnly]
	public WriteStackFrame get_Parent() { }

	internal void Initialize(JsonTypeInfo jsonTypeInfo, object rootValueBoxed = null, bool supportContinuation = false, bool supportAsync = false) { }

	[IsReadOnly]
	public JsonTypeInfo PeekNestedJsonTypeInfo() { }

	public void Pop(bool success) { }

	public string PropertyPath() { }

	public void Push() { }

}

