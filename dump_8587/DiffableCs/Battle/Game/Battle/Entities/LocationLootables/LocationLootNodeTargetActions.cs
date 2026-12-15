namespace Game.Battle.Entities.LocationLootables;

public class LocationLootNodeTargetActions
{
	[CompilerGenerated]
	private readonly TargetAction <LootAction>k__BackingField; //Field offset: 0x10
	private readonly NotificationError _notificationError; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly LootNodeModel _lootNode; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40
	private readonly int _lootNodeEntityId; //Field offset: 0x48
	private readonly LootNodeLootDescription _lootNodeLootDescription; //Field offset: 0x50
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x58
	private readonly bool _suggestsBecomingRobber; //Field offset: 0x60

	public TargetAction LootAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationLootNodeTargetActions(LootNodeModel lootNode, LootNodeViewDescriptions lootNodeViewDescriptions, NotificationError notificationError, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public TargetAction get_LootAction() { }

	private void OnLootAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

