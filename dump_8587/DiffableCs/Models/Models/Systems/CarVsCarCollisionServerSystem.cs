namespace Models.Systems;

public class CarVsCarCollisionServerSystem : CarVsCarCollisionSystem
{

	public CarVsCarCollisionServerSystem(Dictionary<Int32, BattleCharacterModel> characters, PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<CarVsCarSpecialCollisionData> carVsCarSpecialCollisions) { }

	protected virtual bool IsCanApplyTurnWheelsBonnetToTrunkCollisionEffect(CarModel carWithTrunk) { }

}

