namespace Models.Systems;

public abstract class CarVsCarCollisionSystem : IUpdateSystem
{
	private readonly Dictionary<Int32, BattleCharacterModel> _characters; //Field offset: 0x10
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x18
	private readonly PhysicsLinkedListData<CarVsCarSpecialCollisionData> _carVsCarSpecialCollisions; //Field offset: 0x20
	private readonly Random _random; //Field offset: 0x28

	protected CarVsCarCollisionSystem(Dictionary<Int32, BattleCharacterModel> characters, PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<CarVsCarSpecialCollisionData> carVsCarSpecialCollisions) { }

	private int GetRandomInt(CarModel carModel) { }

	private void HandleCarVsCarCollision(long now, CarModel car1, CarModel car2, ref BroadPhaseContactData broadPhaseContact) { }

	private void HandleTurnWheelsBonnetToTrunkCollision(long now, CarModel carWithBonnet, CarModel carWithTrunk) { }

	private bool IsBonnetToTrunkCollision(CarModel car1, CarModel car2, ref BroadPhaseContactData broadPhaseContact, out CarModel carWithBonnet, out CarModel carWithTrunk, out Vector3 contactNormal) { }

	protected abstract bool IsCanApplyTurnWheelsBonnetToTrunkCollisionEffect(CarModel carWithTrunk) { }

	private bool IsCanBeSpecialBonnetToTrunkCollision(CarModel car1, CarModel car2) { }

	private bool IsTurnWheelsBonnetToTrunkCollision(CarModel carWithBonnet, CarModel carWithTrunk, in Vector3 contactNormal) { }

	public override void Update(ITick tick) { }

}

