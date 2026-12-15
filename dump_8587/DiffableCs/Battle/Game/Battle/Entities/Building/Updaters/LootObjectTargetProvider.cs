namespace Game.Battle.Entities.Building.Updaters;

public class LootObjectTargetProvider : TargetProvider
{
	private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel; //Field offset: 0x20
	private readonly ILootObjectModel _lootObjectModel; //Field offset: 0x28
	private readonly LootObjectTargetActions _actions; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly LocationSecurityAlarmDescription _securityAlarmDescription; //Field offset: 0x48
	private readonly UseHintViewDescription _useHintViewDescription; //Field offset: 0x50
	private readonly ITargetObject _targetObject; //Field offset: 0x58
	private readonly TargetItemWithRarity _nameWhenRequired; //Field offset: 0x60
	private readonly TargetItemWithRarity _nameWhenNotRequired; //Field offset: 0x68
	private readonly ComputedLocationDescription _location; //Field offset: 0x70
	private readonly Dictionary<Int32, AccessEntityModel> _accessEntities; //Field offset: 0x78
	private readonly Text<LocalizedString> _requiredItem; //Field offset: 0x80

	public LootObjectTargetProvider(BattleModel battleModel, ILootObjectModel lootObjectModel, LootObjectTargetActions actions, UnavailableTargetActionsKeys unavailableKeys, InventoryItemViewDescriptions itemViewDescriptions, LocationSecurityAlarmDescription securityAlarmDescription, UseHintViewDescription useHintViewDescription, ITargetObject targetObject, TargetItemWithRarity nameWhenRequired, TargetItemWithRarity nameWhenNotRequired) { }

	private AccessEntityModel GetLockingAccessEntity() { }

	protected virtual ITargetAction GetTargetAction() { }

	private void SetAlarmPictogram() { }

}

