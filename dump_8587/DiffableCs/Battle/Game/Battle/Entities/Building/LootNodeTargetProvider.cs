namespace Game.Battle.Entities.Building;

public class LootNodeTargetProvider : TargetProvider
{
	private readonly TargetPriorityViewDescription _priority; //Field offset: 0x20
	private readonly LootNodesTargetActions _targetActions; //Field offset: 0x28
	private readonly HintTipKeys _hintTipKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly LootNodeModel _lootNode; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48

	public LootNodeTargetProvider(TargetPriorityViewDescription priority, LootNodesTargetActions targetActions, HintTipKeys hintTipKeys, IBattleEntitiesModel battleEntitiesModel, LootNodeModel lootNode, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

