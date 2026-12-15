namespace Game.Global.Reputation.Updaters;

public class ReputationChangeCharacterUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ReputationChangeCharacterUpdater <>4__this; //Field offset: 0x20
		public CharacterSexDescription characterSex; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateCustomizeCharacter>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ReputationChangeCharacterUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x10
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x18
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x20
	private readonly IRoomConnection _roomConnection; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x40
	private readonly BattleCharacterModel _playerServerModel; //Field offset: 0x48
	private CharacterSexDescription _characterSex; //Field offset: 0x50

	public ReputationChangeCharacterUpdater(ReputationDialogModel dialogModel, ReputationSceneModel reputationSceneModel, GlobalModel globalModel, SkinCenterModel skinCenterModel, IRoomConnection roomConnection, GlobalLocalizationKeys localizationKeys, BattleCharacterModel playerServerModel) { }

	[AsyncStateMachine(typeof(<SendMessage>d__12))]
	private Task SendMessage(CharacterSexDescription characterSex) { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<UpdateCustomizeCharacter>d__11))]
	private void UpdateCustomizeCharacter() { }

}

