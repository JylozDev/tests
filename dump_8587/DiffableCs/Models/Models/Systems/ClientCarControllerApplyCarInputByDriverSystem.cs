namespace Models.Systems;

public class ClientCarControllerApplyCarInputByDriverSystem : CarControllerApplyCarInputByDriverSystem
{

	public ClientCarControllerApplyCarInputByDriverSystem(PhysicsSceneModel physicsSceneModel, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

}

