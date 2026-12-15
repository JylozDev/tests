namespace Sentry.Unity;

[AddComponentMenu(null)]
[Nullable(0)]
[NullableContext(1)]
public class SentryMonoBehaviour : MonoBehaviour, ISentryMonoBehaviour
{
	[CompilerGenerated]
	private sealed class <AppHangHeartbeatCoroutine>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public Action heartbeat; //Field offset: 0x20
		public TimeSpan interval; //Field offset: 0x28
		[Nullable(0)]
		private WaitForSecondsRealtime <wait>5__2; //Field offset: 0x30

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
		public <AppHangHeartbeatCoroutine>d__4(int <>1__state) { }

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

	private static readonly TimeSpan AppHangHeartbeatInterval; //Field offset: 0x0
	private const string AwakeSpanOrigin = "auto.ui.unity"; //Field offset: 0x0
	[Nullable(2)]
	private static SentryMonoBehaviour _instance; //Field offset: 0x8
	[Nullable(2)]
	private Coroutine _appHangHeartbeat; //Field offset: 0x20
	private readonly ConcurrentQueue<IEnumerator> _coroutineQueue; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private Action ApplicationResuming; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(2)]
	private Action ApplicationPausing; //Field offset: 0x38
	internal bool _isRunning; //Field offset: 0x40
	[Nullable(2)]
	private IApplication _application; //Field offset: 0x48

	[Nullable(2)]
	public event Action ApplicationPausing
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 158
	}

	[Nullable(2)]
	public override event Action ApplicationResuming
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 158
	}

	internal IApplication Application
	{
		internal get { } //Length: 108
		internal set { } //Length: 13
	}

	public static SentryMonoBehaviour Instance
	{
		 get { } //Length: 360
	}

	private static SentryMonoBehaviour() { }

	public SentryMonoBehaviour() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_ApplicationPausing(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_ApplicationResuming(Action value) { }

	[IteratorStateMachine(typeof(<AppHangHeartbeatCoroutine>d__4))]
	private IEnumerator AppHangHeartbeatCoroutine(Action heartbeat, TimeSpan interval) { }

	private void Awake() { }

	public void FinishAwakeSpan() { }

	internal IApplication get_Application() { }

	public static SentryMonoBehaviour get_Instance() { }

	internal void OnApplicationFocus(bool hasFocus) { }

	internal void OnApplicationPause(bool pauseStatus) { }

	private void OnApplicationQuit() { }

	public override void QueueCoroutine(IEnumerator routine) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_ApplicationPausing(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_ApplicationResuming(Action value) { }

	private override Coroutine Sentry.Unity.ISentryMonoBehaviour.StartCoroutine(IEnumerator routine) { }

	internal void set_Application(IApplication value) { }

	internal Coroutine StartAppHangHeartbeat(Action heartbeat, TimeSpan interval) { }

	public Coroutine StartAppHangHeartbeat(Action heartbeat) { }

	public void StartAwakeSpan(MonoBehaviour monoBehaviour) { }

	private void Update() { }

	public void UpdatePauseStatus(bool paused) { }

}

