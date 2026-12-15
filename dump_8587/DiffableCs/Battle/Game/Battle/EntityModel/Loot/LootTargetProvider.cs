namespace Game.Battle.EntityModel.Loot;

public class LootTargetProvider : TargetProvider
{
	private readonly LootTargetActions _lootActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public LootTargetProvider(LootTargetActions lootActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

