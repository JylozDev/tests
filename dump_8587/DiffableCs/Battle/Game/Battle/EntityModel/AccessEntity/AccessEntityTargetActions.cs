namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly Text<Int32> _getAccessHint; //Field offset: 0x38
	private readonly int _entityId; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <GetAccess>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <ResetAccess>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetAction <RepairAccess>k__BackingField; //Field offset: 0x58

	public TargetAction GetAccess
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction RepairAccess
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction ResetAccess
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AccessEntityTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, AccessEntityViewDescription viewDescription, TargetPriorityViewDescription priority, UnavailableTargetActionsKeys unavailableKeys, int entityId) { }

	[CompilerGenerated]
	public TargetAction get_GetAccess() { }

	[CompilerGenerated]
	public TargetAction get_RepairAccess() { }

	[CompilerGenerated]
	public TargetAction get_ResetAccess() { }

	private void StartGetAccess() { }

	private void StartResetAccess() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableGetAccess(LocalizedString invalidNotification, PersonalNotificationActionIds id) { }

	public void UpdateAccessItemCount(int count) { }

}

