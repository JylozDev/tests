namespace Content.ContentWrappers;

public class SceneContent : ILoadedContent, ISceneContent
{
	[CompilerGenerated]
	private struct <Load>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public SceneContent<T> <>4__this; //Field offset: 0x0
		private TaskAwaiter<SceneInstance> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public SceneContent<T> <>4__this; //Field offset: 0x0
		private TaskAwaiter<SceneInstance> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly AssetReference _reference; //Field offset: 0x0
	private readonly bool _needActivate; //Field offset: 0x0
	private T _component; //Field offset: 0x0
	private AsyncOperationHandle<SceneInstance> _handle; //Field offset: 0x0
	[CompilerGenerated]
	private Scene <Scene>k__BackingField; //Field offset: 0x0

	public string Id
	{
		 get { } //Length: 42
	}

	public override bool IsLoaded
	{
		 get { } //Length: 96
	}

	public override float PercentComplete
	{
		 get { } //Length: 133
	}

	public private override Scene Scene
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public T Value
	{
		 get { } //Length: 5
	}

	public SceneContent`1(AssetReference reference, bool needActivate) { }

	public string get_Id() { }

	public override bool get_IsLoaded() { }

	public override float get_PercentComplete() { }

	[CompilerGenerated]
	public override Scene get_Scene() { }

	public T get_Value() { }

	[AsyncStateMachine(typeof(<Load>d__5))]
	public override Task Load() { }

	[CompilerGenerated]
	private void set_Scene(Scene value) { }

	[AsyncStateMachine(typeof(<Unload>d__6))]
	public override Task Unload() { }

}

