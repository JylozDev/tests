namespace Models.Models.CharacterZone;

public class CharacterZoneModel
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly List<PhysicsBodyId> _touches; //Field offset: 0x28

	public CharacterZoneModel(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel) { }

	public bool HasCriminalsInsideZone(PhysicsBodyId zoneTriggerBodyId, out int criminalEntityId) { }

	private bool IsBattleCharacterCop(BattleCharacterModel battleCharacter) { }

	private bool IsBattleCharacterCriminal(BattleCharacterModel battleCharacter) { }

	private bool IsVehicleCriminal(VehicleModel vehicle, out int criminalEntityId) { }

	public void TakeCharactersInsideZone(PhysicsBodyId zoneTriggerBodyId, IEventsSet<Int32> criminalCharacterIds, out bool hasCops) { }

}

