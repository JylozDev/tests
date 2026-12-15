namespace Game.Battle.EntityModel.Door;

public class LocationDoorTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly LocationDoorEntityModel _entityModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x40
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x48
	private SecurityPanelModel _securityPanelModel; //Field offset: 0x50
	private readonly AvailableTargetActionItem _unlockDoorWithinMultiUnlock; //Field offset: 0x58
	private bool _isAlarmEnabled; //Field offset: 0x60
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "UnlockWithLockpick"})]
	private readonly ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> <MultiUnlock>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly TargetAction <Unlock>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <UnlockWithKey>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <Close>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnlockUnavailableRole>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnlockWithKeyUnavailableRole>k__BackingField; //Field offset: 0xA0

	public TargetAction Close
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "UnlockWithLockpick"})]
	public ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> MultiUnlock
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Unlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction UnlockUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction UnlockWithKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnavailableTargetAction UnlockWithKeyUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationDoorTargetActions(DoorViewDescriptions doorViewDescriptions, LocationDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, TargetActionPriority priority) { }

	private bool AlarmEnabled() { }

	private void CloseDoor() { }

	[CompilerGenerated]
	public TargetAction get_Close() { }

	[CompilerGenerated]
	public ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> get_MultiUnlock() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	[CompilerGenerated]
	public TargetAction get_Unlock() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnlockUnavailableRole() { }

	[CompilerGenerated]
	public TargetAction get_UnlockWithKey() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnlockWithKeyUnavailableRole() { }

	private void OpenCloseUnavailable(LocalizedString localizedString, PersonalNotificationActionIds id) { }

	private void OpenDoor() { }

	private void SetAlarmPictogram(bool isAlarmEnabled) { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableUnlock() { }

	private void UnlockDoor() { }

	private void UnlockWithLockpickDoor() { }

	public void UpdateAlarmEnabled() { }

}

