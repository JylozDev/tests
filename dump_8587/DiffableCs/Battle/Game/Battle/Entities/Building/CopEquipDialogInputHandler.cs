namespace Game.Battle.Entities.Building;

public class CopEquipDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public CopPresetDescription preset; //Field offset: 0x10
		public CopEquipDialogInputHandler <>4__this; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public CopEquipDialogInputHandler <>4__this; //Field offset: 0x10
		public CopPresetDescription copPreset; //Field offset: 0x18
		public ModalDialogBuilder builder; //Field offset: 0x20

		public <>c__DisplayClass19_0() { }

		internal void <ResolveManualSwitch>g__SwitchCopPresetClosure|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public CopEquipDialogInputHandler <>4__this; //Field offset: 0x10
		public CopPresetDescription copPreset; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <ResolveCopRevival>b__0() { }

	}

	[CompilerGenerated]
	private struct <ResolveBecomeCop>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CopEquipDialogInputHandler <>4__this; //Field offset: 0x28
		public CopPresetDescription copPreset; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReviveAsCopWithPreset>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CopEquipDialogInputHandler <>4__this; //Field offset: 0x28
		public CopPresetDescription copPreset; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SwitchCopPreset>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CopEquipDialogInputHandler <>4__this; //Field offset: 0x28
		public CopPresetDescription copPreset; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CopEquipDialogModel _dialogModel; //Field offset: 0x10
	private readonly IRoomConnection _battleRoom; //Field offset: 0x18
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly GlobalModel _globalModel; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly CopPresetViewDescriptions _copPresetViewDescriptions; //Field offset: 0x48
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x50
	private readonly PartyModel _partyModel; //Field offset: 0x58
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x60
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x68
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x70
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x78
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x80
	private bool _isInProgress; //Field offset: 0x88
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x90

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public CopEquipDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, IRoomConnection battleRoom, CopEquipDialogView dialogView, List<CopEquipmentCardView> equipCards, BattleUISoundModel battleUiSoundModel, PointerButtonsItemModel forTooltipModel, BattleScreenContent content, GlobalScreenContent globalScreenContent, InteractRaycastModel interactRaycastModel) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private CopPresetDescription GetCurrentPreset(CopPresetDescription preset) { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<ResolveBecomeCop>d__22))]
	private void ResolveBecomeCop(CopPresetDescription copPreset) { }

	private void ResolveCopRevival(CopPresetDescription copPreset, PlayerEntityModel player) { }

	private void ResolveManualSwitch(CopPresetDescription copPreset) { }

	[AsyncStateMachine(typeof(<ReviveAsCopWithPreset>d__23))]
	private void ReviveAsCopWithPreset(CopPresetDescription copPreset) { }

	[AsyncStateMachine(typeof(<SwitchCopPreset>d__20))]
	private void SwitchCopPreset(CopPresetDescription copPreset) { }

	private void SwitchPreset(CopPresetDescription copPreset) { }

}

