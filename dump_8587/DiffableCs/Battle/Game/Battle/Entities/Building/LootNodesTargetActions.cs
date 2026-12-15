namespace Game.Battle.Entities.Building;

public class LootNodesTargetActions
{
	private readonly NotificationError _notificationError; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	private readonly LocationLootNodeDescription _locationLootNodeDescription; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly int _lootNodeEntityId; //Field offset: 0x40
	private readonly LootNodeDescription _lootNodeDescription; //Field offset: 0x48
	private readonly LootNodeLootDescription _lootNodeLootDescription; //Field offset: 0x50
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x58
	private readonly UseHintViewDescription _useHints; //Field offset: 0x60
	private bool _isRequesting; //Field offset: 0x68
	private bool _isAlarmEnabled; //Field offset: 0x69
	[CompilerGenerated]
	private readonly List<ITargetActionItem> <Variants>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly MultiTargetAction <Action>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <LootingAction>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <UnlockAction>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <UnlockWithLockpickAction>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <UnlockWithoutLockpickAction>k__BackingField; //Field offset: 0x98

	public MultiTargetAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem LootingAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetActionWithNotificationItem UnlockAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetActionWithNotificationItem UnlockWithLockpickAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetActionWithNotificationItem UnlockWithoutLockpickAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public List<ITargetActionItem> Variants
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodesTargetActions(LootNodeViewDescriptions lootNodeViewDescriptions, HintTipKeys hintTipKeys, NotificationError notificationError, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, LocationLootNodeDescription locationLootNodeDescription, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent) { }

	public bool AlarmEnabled() { }

	private void BeginNodeLooting() { }

	[CompilerGenerated]
	public MultiTargetAction get_Action() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_LootingAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_UnlockAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_UnlockWithLockpickAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_UnlockWithoutLockpickAction() { }

	[CompilerGenerated]
	public List<ITargetActionItem> get_Variants() { }

	private void SetAlarmPictogram(bool isAlarmEnabled) { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableLooting(LocalizedString notification, PersonalNotificationActionIds id) { }

	private void UnavailableUnlock(LocalizedString notification, PersonalNotificationActionIds id) { }

	private void Unlock() { }

	private void UnlockWithLockpick() { }

	public void UpdateAlarmEnabled() { }

}

