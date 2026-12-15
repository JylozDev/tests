namespace Game.Battle.Entities.LocationLootables;

public class LocationLootObjectTargetProvider : TargetActionsProvider
{
	private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel; //Field offset: 0x20
	private readonly ILootObjectModel _lootObjectModel; //Field offset: 0x28
	private readonly LocationLootObjectTargetActions _actions; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly ITargetObject _targetObject; //Field offset: 0x48
	private readonly TargetItemWithRarity _nameWhenRequired; //Field offset: 0x50
	private readonly TargetItemWithRarity _nameWhenNotRequired; //Field offset: 0x58
	private readonly Text<LocalizedString> _requiredItem; //Field offset: 0x60
	private readonly LocalizedString _unavailableRoleNotification; //Field offset: 0x68
	private readonly LocalizedString _unavailableRoleDescription; //Field offset: 0x70

	public LocationLootObjectTargetProvider(BattleModel battleModel, ILootObjectModel lootObjectModel, LocationLootObjectTargetActions actions, UnavailableTargetActionsKeys unavailableKeys, InventoryItemViewDescriptions itemViewDescriptions, ITargetObject targetObject, TargetItemWithRarity nameWhenRequired, TargetItemWithRarity nameWhenNotRequired) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

