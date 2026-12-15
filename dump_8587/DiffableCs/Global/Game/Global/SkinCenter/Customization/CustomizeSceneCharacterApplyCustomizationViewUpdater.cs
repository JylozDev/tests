namespace Game.Global.SkinCenter.Customization;

public class CustomizeSceneCharacterApplyCustomizationViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public IApplyCustomization applyCustomization; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <Customize>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Task loadingTask; //Field offset: 0x28
		public CustomizeSceneCharacterApplyCustomizationViewUpdater <>4__this; //Field offset: 0x30
		public int version; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ISkinLoadingModel _loadingModel; //Field offset: 0x10
	private readonly IApplyCustomization _applyCustomization; //Field offset: 0x18
	private readonly IRegisterDisposable _disposable; //Field offset: 0x20
	private int _loadingCounter; //Field offset: 0x28
	private int _lastAwaitedVersion; //Field offset: 0x2C

	public CustomizeSceneCharacterApplyCustomizationViewUpdater(ISkinLoadingModel loadingModel, IApplyCustomization applyCustomization, IRegisterDisposable disposable) { }

	[AsyncStateMachine(typeof(<Customize>d__7))]
	private void Customize(Task loadingTask, int version) { }

	public override void Update() { }

}

