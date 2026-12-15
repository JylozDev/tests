namespace Game.Battle.EntityModel.VehicleLoot;

public class VehicleLootTargetProvider : TargetProvider
{
	private readonly VehicleLootTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28

	public VehicleLootTargetProvider(VehicleLootTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel) { }

	protected virtual ITargetAction GetTargetAction() { }

}

