namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterChangeSexUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <OnChangeCharacterSex>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterChangeSexUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x20
	private readonly SkinsCheatStateModel _skinsCheatStateModel; //Field offset: 0x28
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x40
	private readonly IRoomConnection _roomConnection; //Field offset: 0x48

	public SkinCenterChangeSexUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, IRoomConnection roomConnection, GlobalLocalizationKeys localizationKeys, SkinsCheatStateModel skinsCheatStateModel, SkinCenterModel skinCenterModel) { }

	[AsyncStateMachine(typeof(<OnChangeCharacterSex>d__10))]
	private void OnChangeCharacterSex() { }

	public override void Update() { }

}

