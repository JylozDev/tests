namespace Game.Battle.EntityModel.Container;

public class ContainerTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly ContainerModel _serverModel; //Field offset: 0x18
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x40
	private readonly UseHintViewDescription _useHints; //Field offset: 0x48
	private readonly AvailableTargetActionItem _unlockWithinMultiUnlock; //Field offset: 0x50
	private SecurityPanelModel _securityPanelModel; //Field offset: 0x58
	private readonly DeferredOpenModel _deferredOpenModel; //Field offset: 0x60
	private bool _isUnderAlarm; //Field offset: 0x68
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "UnlockWithLockpick"})]
	private readonly ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> <MultiUnlock>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetAction <Unlock>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetAction <UnlockWithKey>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <Loot>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TargetAction <SetDrill>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly TargetAction <RemoveDrill>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <UnlockWithKeyItem>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <SetDrillItem>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly MultiTargetAction <UnlockWithKeyOrSetDrill>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnlockUnavailableRole>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly UnavailableTargetAction <KeyRequiredUnavailableRole>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly UnavailableTargetAction <LootUnavailableRole>k__BackingField; //Field offset: 0xD0

	public UnavailableTargetAction KeyRequiredUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnavailableTargetAction LootUnavailableRole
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

	public TargetAction RemoveDrill
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction SetDrill
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetActionWithNotificationItem SetDrillItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Unlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public TargetActionWithNotificationItem UnlockWithKeyItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MultiTargetAction UnlockWithKeyOrSetDrill
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ContainerTargetActions(BattleModel battleModel, ContainerModel serverModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent) { }

	private bool AlarmEnabled() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_KeyRequiredUnavailableRole() { }

	[CompilerGenerated]
	public TargetAction get_Loot() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_LootUnavailableRole() { }

	[CompilerGenerated]
	public ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> get_MultiUnlock() { }

	[CompilerGenerated]
	public TargetAction get_RemoveDrill() { }

	[CompilerGenerated]
	public TargetAction get_SetDrill() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_SetDrillItem() { }

	[CompilerGenerated]
	public TargetAction get_Unlock() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnlockUnavailableRole() { }

	[CompilerGenerated]
	public TargetAction get_UnlockWithKey() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_UnlockWithKeyItem() { }

	[CompilerGenerated]
	public MultiTargetAction get_UnlockWithKeyOrSetDrill() { }

	private void LootContainer() { }

	private void RemoveDrillFromContainer() { }

	private void SetAlarmPictogram(bool isUnderAlarm) { }

	private void SetDrillOnContainer() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableLoot() { }

	private void UnavailableUnlock() { }

	private void UnlockContainer() { }

	private void UnlockWithLockpick() { }

	public void UpdateAlarmPictogram() { }

}

