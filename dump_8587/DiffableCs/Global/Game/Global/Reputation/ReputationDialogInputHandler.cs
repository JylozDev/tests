namespace Game.Global.Reputation;

public class ReputationDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <OnApply>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ReputationDialogInputHandler <>4__this; //Field offset: 0x28
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x18
	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x20
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x28
	private readonly CompositeButtonView _applyButton; //Field offset: 0x30
	private readonly ValueTuple<InputMask, IUpdater>[] _handler; //Field offset: 0x38
	private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandler; //Field offset: 0x40
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x48
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x50
	private readonly IImprisonmentYearsReadonlyModel _claimedImprisonmentYearsModel; //Field offset: 0x58
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x60
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x68
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x70
	private readonly IRoomConnection _roomConnection; //Field offset: 0x78
	private bool _isUnlockAwardProgress; //Field offset: 0x80
	protected readonly List<IUpdater> _updaters; //Field offset: 0x88
	private readonly TattooUnlockInfoViewDescriptions _tattooUnlockInfoViewDescriptions; //Field offset: 0x90
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x98

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	protected ReputationDialogInputHandler(GlobalModel globalModel, ReputationViewModel reputationViewModel, ReputationDialogModel dialogModel, ReputationSceneModel reputationSceneModel, ReputationDialogView view, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions, BattleCharacterModel playerServerModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<OnApply>d__25))]
	private void OnApply() { }

	private void OnClose() { }

	private void OnFinalReward() { }

	private void OnInfo() { }

	private void OnNextSet() { }

	private void OnPreviousSet() { }

	private void OnSexSwitch() { }

	private void OnSkinCenterDialog() { }

	private void TrySetAwardDescriptionIndex(int index) { }

}

