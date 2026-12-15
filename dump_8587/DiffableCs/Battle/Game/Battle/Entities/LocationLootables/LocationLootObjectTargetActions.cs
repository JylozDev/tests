namespace Game.Battle.Entities.LocationLootables;

public class LocationLootObjectTargetActions
{
	[CompilerGenerated]
	private readonly TargetAction <TakeAction>k__BackingField; //Field offset: 0x10
	private readonly int _entityId; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly NotificationError _notificationError; //Field offset: 0x38
	private readonly ILootObjectModel _lootObjectModel; //Field offset: 0x40
	private readonly LootObjectItemDescription _lootObjectItemDescription; //Field offset: 0x48
	private readonly UseEntityCommandDescription _useEntityCommandDescription; //Field offset: 0x50
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x58
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x60
	private readonly bool _suggestsBecomingRobber; //Field offset: 0x68

	public TargetAction TakeAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationLootObjectTargetActions(ILootObjectModel lootObjectModel, int entityId, BattleScreenContent battleScreenContent, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, LootObjectItemDescription lootObjectItemDescription, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel) { }

	[CompilerGenerated]
	public TargetAction get_TakeAction() { }

	private void OnTakeAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

