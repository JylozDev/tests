namespace Models.Systems;

public class ClientHelicopterControllerApplyHelicopterInputByDriverSystem : HelicopterControllerApplyHelicopterInputByDriverSystem
{

	public ClientHelicopterControllerApplyHelicopterInputByDriverSystem(PhysicsSceneModel physicsSceneModel, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

}

