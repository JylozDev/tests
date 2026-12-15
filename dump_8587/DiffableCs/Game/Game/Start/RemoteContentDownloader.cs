namespace Game.Start;

public class RemoteContentDownloader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResourceLocator, IEnumerable`1<Object>> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Object> <HasContentToDownload>b__7_0(IResourceLocator x) { }

	}

	[CompilerGenerated]
	private sealed class <AnimateProgress>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AsyncOperationHandle handle; //Field offset: 0x20
		public RemoteContentDownloader <>4__this; //Field offset: 0x38
		private float <size>5__2; //Field offset: 0x40
		private string <measureStr>5__3; //Field offset: 0x48

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <AnimateProgress>d__9(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <DownloadAndCache>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, Unit>> <>t__builder; //Field offset: 0x8
		public IList<IResourceLocation> resourceLocations; //Field offset: 0x10
		public StartLoadingModel startLoadingModel; //Field offset: 0x18
		public RemoteContentDownloader <>4__this; //Field offset: 0x20
		private bool <isLoaded>5__2; //Field offset: 0x28
		private AsyncOperationHandle <downloadHandle>5__3; //Field offset: 0x30
		private TaskAwaiter<Int64> <>u__1; //Field offset: 0x48
		private TaskAwaiter<Object> <>u__2; //Field offset: 0x50
		private object <>u__3; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchCatalogUpdates>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, List`1<String>>> <>t__builder; //Field offset: 0x8
		private int <i>5__2; //Field offset: 0x10
		private AsyncOperationHandle<List`1<String>> <checkHandle>5__3; //Field offset: 0x18
		private TaskAwaiter<List`1<String>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HasContentToDownload>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<ValueTuple`2<Int64, IEither`2<Unit, IList`1<IResourceLocation>>>> <>t__builder; //Field offset: 0x8
		private IList<IResourceLocation> <locations>5__2; //Field offset: 0x10
		private TaskAwaiter<IList`1<IResourceLocation>> <>u__1; //Field offset: 0x18
		private TaskAwaiter<Int64> <>u__2; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateCatalogs>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, Unit>> <>t__builder; //Field offset: 0x8
		private List<String> <updatedCatalogs>5__2; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18
		private int <i>5__3; //Field offset: 0x20
		private AsyncOperationHandle<List`1<IResourceLocator>> <updateHandle>5__4; //Field offset: 0x28
		private TaskAwaiter<List`1<IResourceLocator>> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum Size : int
	{
		B = 0,
		Kb = 1,
		Mb = 2,
		Gb = 3,
		Tb = 4,
	}

	private const int TRY_COUNT = 3; //Field offset: 0x0
	private readonly StartLoadingModel _loadingModel; //Field offset: 0x10
	private readonly IScheduler _scheduler; //Field offset: 0x18
	private readonly ReloadAddressablesDialogModel _reloadAddressablesDialogModel; //Field offset: 0x20

	public RemoteContentDownloader(StartLoadingModel loadingModel, IScheduler scheduler, ReloadAddressablesDialogModel reloadAddressablesDialogModel) { }

	[IteratorStateMachine(typeof(<AnimateProgress>d__9))]
	private IEnumerator AnimateProgress(AsyncOperationHandle handle) { }

	[AsyncStateMachine(typeof(<DownloadAndCache>d__8))]
	public IAwaiter<IEither`2<StartGameError, Unit>> DownloadAndCache(IList<IResourceLocation> resourceLocations, StartLoadingModel startLoadingModel) { }

	[AsyncStateMachine(typeof(<FetchCatalogUpdates>d__6))]
	private static IAwaiter<IEither`2<String, List`1<String>>> FetchCatalogUpdates() { }

	[AsyncStateMachine(typeof(<HasContentToDownload>d__7))]
	public IAwaiter<ValueTuple`2<Int64, IEither`2<Unit, IList`1<IResourceLocation>>>> HasContentToDownload() { }

	[AsyncStateMachine(typeof(<UpdateCatalogs>d__5))]
	public IAwaiter<IEither`2<StartGameError, Unit>> UpdateCatalogs() { }

}

