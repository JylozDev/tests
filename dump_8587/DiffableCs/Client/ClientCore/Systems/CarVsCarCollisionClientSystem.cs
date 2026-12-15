namespace ClientCore.Systems;

public class CarVsCarCollisionClientSystem : CarVsCarCollisionSystem
{
	private readonly Dictionary<Int32, CarModel> _predictedCars; //Field offset: 0x30

	public CarVsCarCollisionClientSystem(Dictionary<Int32, BattleCharacterModel> characters, PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<CarVsCarSpecialCollisionData> carVsCarSpecialCollisions, Dictionary<Int32, CarModel> predictedCars) { }

	protected virtual bool IsCanApplyTurnWheelsBonnetToTrunkCollisionEffect(CarModel carWithTrunk) { }

}

