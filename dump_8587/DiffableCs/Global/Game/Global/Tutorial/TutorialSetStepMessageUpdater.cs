namespace Game.Global.Tutorial;

public class TutorialSetStepMessageUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendTutorialStep>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TutorialSetStepMessageUpdater <>4__this; //Field offset: 0x28
		public TutorialStepDescription step; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly ScreensModel _screensModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x28
	private readonly IRoomConnection _roomConnection; //Field offset: 0x30
	private TutorialStepDescription _tutorialStep; //Field offset: 0x38
	private bool _isRequesting; //Field offset: 0x40
	private bool _canSentNotification; //Field offset: 0x41
	private bool _isDisable; //Field offset: 0x42
	private TutorialStepDescription _lastSentNotificationByStep; //Field offset: 0x48

	public TutorialSetStepMessageUpdater(TutorialModel tutorialModel, ScreensModel screensModel, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection roomConnection, IRegisterDisposable registerDisposable) { }

	private void Disable() { }

	[AsyncStateMachine(typeof(<SendTutorialStep>d__13))]
	private void SendTutorialStep(TutorialStepDescription step) { }

	public override void Update() { }

}

