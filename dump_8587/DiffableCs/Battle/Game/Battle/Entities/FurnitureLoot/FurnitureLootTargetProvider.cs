namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootTargetProvider : TargetProvider
{
	private readonly FurnitureLootTargetActions _targetActions; //Field offset: 0x20
	private readonly FurnitureLootEntityModel _lootEntityModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38

	public FurnitureLootTargetProvider(FurnitureLootTargetActions targetActions, FurnitureLootEntityModel lootEntityModel, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel) { }

	protected virtual ITargetAction GetTargetAction() { }

}

