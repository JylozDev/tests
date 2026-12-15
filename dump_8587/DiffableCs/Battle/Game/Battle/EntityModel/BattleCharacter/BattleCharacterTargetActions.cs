namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterTargetActions
{
	[CompilerGenerated]
	private struct <SendAcceptBribeMessage>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattleCharacterTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly PlayerContextMenuModel _playerContextMenuModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x48
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x50
	private readonly IRoomConnection _roomConnectionBattle; //Field offset: 0x58
	private bool _isSendingAcceptBribe; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TargetAction <Arrest>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly TargetAction <InterruptArrested>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetAction <ContextInteraction>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <Revive>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly ITargetAction <InterruptArrestedUnavailableRole>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <AcceptBribe>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TargetAction <ForceArrest>k__BackingField; //Field offset: 0x98

	public TargetAction AcceptBribe
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Arrest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction ContextInteraction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction ForceArrest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction InterruptArrested
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction InterruptArrestedUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Revive
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterTargetActions(BattleScreenContent battleScreenContent, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, BattleCharacterModel battleCharacterModel, GlobalUISoundModel uiSoundModel, IRoomConnection roomConnectionBattle) { }

	private void AcceptBribeAction() { }

	private void ArrestAction() { }

	private void ContextInteractionAction() { }

	private void ForceArrestAction() { }

	[CompilerGenerated]
	public TargetAction get_AcceptBribe() { }

	[CompilerGenerated]
	public TargetAction get_Arrest() { }

	[CompilerGenerated]
	public TargetAction get_ContextInteraction() { }

	[CompilerGenerated]
	public TargetAction get_ForceArrest() { }

	[CompilerGenerated]
	public TargetAction get_InterruptArrested() { }

	[CompilerGenerated]
	public ITargetAction get_InterruptArrestedUnavailableRole() { }

	[CompilerGenerated]
	public TargetAction get_Revive() { }

	private void InterruptArrestedAction() { }

	private void ReviveAction() { }

	[AsyncStateMachine(typeof(<SendAcceptBribeMessage>d__17))]
	private void SendAcceptBribeMessage() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableArrest(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableInterruptArrest() { }

}

