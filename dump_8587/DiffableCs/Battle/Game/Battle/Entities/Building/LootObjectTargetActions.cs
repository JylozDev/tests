namespace Game.Battle.Entities.Building;

public class LootObjectTargetActions
{
	private readonly int _entityId; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly NotificationError _notificationError; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly LootObjectItemDescription _lootObjectItemDescription; //Field offset: 0x40
	private readonly UseEntityCommandDescription _useEntityCommandDescription; //Field offset: 0x48
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x50
	private readonly InventoryIntention _intention; //Field offset: 0x58
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TargetAction <Take>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly UnavailableTargetAction <TakeUnavailableRole>k__BackingField; //Field offset: 0x70

	public TargetAction Take
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction TakeUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootObjectTargetActions(int entityId, BattleScreenContent battleScreenContent, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, LootObjectItemDescription lootObjectItemDescription, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel) { }

	[CompilerGenerated]
	public TargetAction get_Take() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_TakeUnavailableRole() { }

	public static void GetLootItemNames(InventoryItemViewDescriptions inventoryItemViewDescriptions, BattleScreenContent battleScreenContent, LootObjectItemDescription lootObjectItemDescription, out TargetItemWithRarity nameWhenRequired, out TargetItemWithRarity nameWhenNotRequired) { }

	private void TakeLootObject() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableTake() { }

}

