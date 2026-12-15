namespace Game.Battle.Entities.Building.Updaters;

public class BuildingCargoTargetProvider : TargetProvider
{
	private readonly Collider _collider; //Field offset: 0x20
	private readonly UnityRaycastTargetOptions _targetOptions; //Field offset: 0x28
	private readonly CargoTargetActions _targetActions; //Field offset: 0x30
	private readonly IBuildingCargoModel _cargoModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private ITargetAction _wasTargetAction; //Field offset: 0x58

	public BuildingCargoTargetProvider(CargoTargetActions targetActions, IBuildingCargoModel cargoModel, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

