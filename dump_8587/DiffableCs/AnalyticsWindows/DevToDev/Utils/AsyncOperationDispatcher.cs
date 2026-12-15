namespace DevToDev.Utils;

internal class AsyncOperationDispatcher : MonoBehaviour, IMainThreadDispatcher
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Func<T> method; //Field offset: 0x0
		public TaskCompletionSource<T> taskCompletionSource; //Field offset: 0x0

		public <>c__DisplayClass24_0`1() { }

		internal void <InvokeInMainThread>b__0() { }

	}

	[CompilerGenerated]
	private struct <InvokeInMainThread>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Func<T> method; //Field offset: 0x0
		public AsyncOperationDispatcher <>4__this; //Field offset: 0x0
		private TaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string GAMEOBJECT_NAME = "[devtodev_AsyncOperationDispatcher]"; //Field offset: 0x0
	private static AsyncOperationDispatcher instance; //Field offset: 0x0
	private static object lockObject; //Field offset: 0x8
	[CompilerGenerated]
	private static string <ApplicationVersion>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static string <Bundle>k__BackingField; //Field offset: 0x18
	private readonly ConcurrentQueue<Action> executionQueue; //Field offset: 0x20

	public private static string ApplicationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public private static string Bundle
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public static bool IsExist
	{
		 get { } //Length: 126
	}

	private static AsyncOperationDispatcher() { }

	public AsyncOperationDispatcher() { }

	private void Awake() { }

	internal void DispatchInMainThread(Action action) { }

	internal static void EnsureCreated() { }

	private void FixedUpdate() { }

	[CompilerGenerated]
	public static string get_ApplicationVersion() { }

	[CompilerGenerated]
	public static string get_Bundle() { }

	public static bool get_IsExist() { }

	private static string GetApplicationVersion() { }

	private static string GetBundle() { }

	internal static AsyncOperationDispatcher Instance() { }

	[AsyncStateMachine(typeof(<InvokeInMainThread>d__24`1))]
	public override Task<T> InvokeInMainThread(Func<T> method) { }

	private void OnDestroy() { }

	private void RunQueue() { }

	[CompilerGenerated]
	private static void set_ApplicationVersion(string value) { }

	[CompilerGenerated]
	private static void set_Bundle(string value) { }

	public static void TryToExecute(Action action) { }

}

