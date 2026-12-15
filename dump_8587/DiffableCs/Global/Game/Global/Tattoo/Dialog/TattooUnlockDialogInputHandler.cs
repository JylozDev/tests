namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <UnlockAndSetTattoo>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TattooUnlockDialogInputHandler <>4__this; //Field offset: 0x28
		private ImprisonmentAwardItemDescription <awardItemDescription>5__2; //Field offset: 0x30
		private int <unlockSessionId>5__3; //Field offset: 0x38
		private bool <success>5__4; //Field offset: 0x3C
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly TattooUnlockDialogModel _tattooUnlockDialogModel; //Field offset: 0x10
	private readonly ImprisonmentAwardClaimStateModel _claimStateModel; //Field offset: 0x18
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x20
	private readonly ICustomizationModel _customization; //Field offset: 0x28
	private readonly IRoomConnection _roomConnection; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x48
	private readonly IImprisonmentYearsReadonlyModel _claimedImprisonmentYearsModel; //Field offset: 0x50
	private bool _isProgress; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x60

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public TattooUnlockDialogInputHandler(GlobalModel globalModel, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IRoomConnection roomConnection, InputActions inputActions, TattooUnlockDialogView view, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, GlobalUISoundModel uiSoundModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel) { }

	private void Close() { }

	private void Confirm() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<UnlockAndSetTattoo>d__17))]
	private void UnlockAndSetTattoo() { }

}

