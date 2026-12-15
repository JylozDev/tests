namespace Game.Battle.Entities.BattleCharacter.InVehicle;

public class CharacterWarpInVehicleModelUpdater : IUpdater
{
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly VehiclesClientModel _vehiclesModel; //Field offset: 0x20
	private readonly SetMovementModel _setMovement; //Field offset: 0x28
	private readonly IRotationModel _setRotation; //Field offset: 0x30

	public CharacterWarpInVehicleModelUpdater(InVehicleModel inVehicleModel, WorldEntitiesModel worldEntitiesModel, VehiclesClientModel vehiclesModel, SetMovementModel setMovement, IRotationModel setRotation) { }

	public override void Update() { }

}

