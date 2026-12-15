namespace Game.Battle.Entities.LocationLootables;

public class LocationLootNodeTargetProvider : TargetActionsProvider
{
	private readonly LocationLootNodeTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly LootNodeModel _lootNode; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly LocalizedString _unavailableRoleNotification; //Field offset: 0x40
	private readonly LocalizedString _unavailableRoleDescription; //Field offset: 0x48

	public LocationLootNodeTargetProvider(LocationLootNodeTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, LootNodeModel lootNode, UnavailableTargetActionsKeys unavailableKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

