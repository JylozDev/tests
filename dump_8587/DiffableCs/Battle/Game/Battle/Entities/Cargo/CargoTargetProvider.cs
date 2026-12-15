namespace Game.Battle.Entities.Cargo;

public class CargoTargetProvider : TargetProvider
{
	private readonly CargoTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public CargoTargetProvider(CargoTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

