namespace Game.Battle.EntityModel.CopJob;

public class CopJobTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public ModalDialogBuilder builder; //Field offset: 0x10
		public CopJobTargetActions <>4__this; //Field offset: 0x18
		public PlayerPrefsConfirmationFlag confirmationFlag; //Field offset: 0x20

		public <>c__DisplayClass37_0() { }

		internal void <FinishCopJobConfirmation>g__FinishCopJobClosure|0() { }

	}

	[CompilerGenerated]
	private struct <FinishCopJob>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CopJobTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartCopJob>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CopJobTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly int _copPointEntityId; //Field offset: 0x28
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x40
	private readonly CopJobView _view; //Field offset: 0x48
	private readonly InputActions _inputActions; //Field offset: 0x50
	private readonly CopPresetViewDescriptions _copPresetViewDescriptions; //Field offset: 0x58
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x60
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x68
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x70
	private bool _isInProcess; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <BecomeCopAction>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetAction <BecomeCitizenAction>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <ManageEquipAction>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TargetAction <GetPaidAction>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly TargetAction <PoliceBadgeRepositoryAction>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly TargetAction <TalkAction>k__BackingField; //Field offset: 0xA8

	public TargetAction BecomeCitizenAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction BecomeCopAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction GetPaidAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction ManageEquipAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction PoliceBadgeRepositoryAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction TalkAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CopJobTargetActions(GlobalModel globalModel, BattleModel battleModel, IRoomConnection roomConnections, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, CopJobView view) { }

	[AsyncStateMachine(typeof(<FinishCopJob>d__38))]
	private void FinishCopJob() { }

	private void FinishCopJobConfirmation() { }

	[CompilerGenerated]
	public TargetAction get_BecomeCitizenAction() { }

	[CompilerGenerated]
	public TargetAction get_BecomeCopAction() { }

	[CompilerGenerated]
	public TargetAction get_GetPaidAction() { }

	[CompilerGenerated]
	public TargetAction get_ManageEquipAction() { }

	[CompilerGenerated]
	public TargetAction get_PoliceBadgeRepositoryAction() { }

	[CompilerGenerated]
	public TargetAction get_TalkAction() { }

	private void GetPaidDialog() { }

	private void OpenCopEquipDialog() { }

	private void OpenPoliceBadgeRepository() { }

	private void ShowChooseCopEquipDialog() { }

	[AsyncStateMachine(typeof(<StartCopJob>d__35))]
	private void StartCopJob() { }

	private void Talk() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id) { }

}

