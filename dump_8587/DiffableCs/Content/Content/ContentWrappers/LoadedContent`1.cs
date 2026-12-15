namespace Content.ContentWrappers;

public abstract class LoadedContent : ILoadedContent<T>, ILoadedContent, IIdentifiedAsset
{
	[CompilerGenerated]
	private struct <LoadingSequence>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public Task preloadTask; //Field offset: 0x0
		public LoadedContent<T> <>4__this; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0
		private TaskAwaiter<Object> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public LoadedContent<T> <>4__this; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	protected const string _errorMsg = "Content wasn't loaded before generating"; //Field offset: 0x0
	protected readonly AssetReference _reference; //Field offset: 0x0
	private bool _isUnloadingRequested; //Field offset: 0x0
	private bool _isAfterUnloadAllowed; //Field offset: 0x0
	private bool _isLoading; //Field offset: 0x0
	private bool _isLoaded; //Field offset: 0x0
	private int _counter; //Field offset: 0x0
	private Task _innerLoadTask; //Field offset: 0x0
	protected readonly bool _debug; //Field offset: 0x0

	protected AsyncOperationHandle CurrentHandle
	{
		 get { } //Length: 43
	}

	public override string Id
	{
		 get { } //Length: 42
	}

	public override bool IsLoaded
	{
		 get { } //Length: 5
	}

	public override float PercentComplete
	{
		 get { } //Length: 130
	}

	public override string SubAsset
	{
		 get { } //Length: 42
	}

	public override T Value
	{
		 get { } //Length: 211
	}

	protected LoadedContent`1(AssetReference reference, LoadFlags loadFlags) { }

	private LoadedContent`1() { }

	protected abstract void AfterLoad() { }

	protected abstract void AfterUnload() { }

	protected AsyncOperationHandle get_CurrentHandle() { }

	public override string get_Id() { }

	public override bool get_IsLoaded() { }

	public override float get_PercentComplete() { }

	public override string get_SubAsset() { }

	public override T get_Value() { }

	public override Task Load() { }

	[AsyncStateMachine(typeof(<LoadingSequence>d__23))]
	private Task LoadingSequence(Task preloadTask) { }

	public void LoadSync() { }

	[AsyncStateMachine(typeof(<Unload>d__24))]
	public override Task Unload() { }

}

