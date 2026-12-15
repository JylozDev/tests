namespace Models.Systems;

public abstract class VehicleVsCharacterCollisionSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x18
	private readonly LocationDescription _location; //Field offset: 0x20
	private readonly PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> _vehicleVsCharacterSpecialCollisions; //Field offset: 0x28
	private readonly float _allowedPenetration; //Field offset: 0x30

	protected VehicleVsCharacterCollisionSystem(PhysicsSceneModel physicsSceneModel, Dictionary<Int32, BattleCharacterModel> battleCharacters, LocationDescription location, PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> vehicleVsCharacterSpecialCollisions) { }

	protected abstract void ApplyKnockdown(long now, BattleCharacterModel battleCharacter, VehicleModel vehicle, in Vector3 vehiclePosition, in Quaternion vehicleOrientation) { }

	private ManifoldPoint FindDeepestManifoldPoint(ref BroadPhaseContactData broadPhaseContact) { }

	private void HandleVehicleVsBattleCharacterCollision(long now, VehicleModel vehicle, BattleCharacterModel battleCharacter, ref BroadPhaseContactData broadPhaseContact, bool isInverted) { }

	private bool IsBattleCharacterHaveOppositePressure(BattleCharacterModel battleCharacter, in Vector3 pressureDirection, float contactDistanceAbs) { }

	private bool IsKnockedDownByVehicleContactVelocity(in Vector3 vehicleLinearVelocity, in Vector3 contactDirectionTowardsCharacter, in Vector3 vehicleForward) { }

	private bool IsKnockedDownByVehiclePressure(BattleCharacterModel battleCharacter, in Vector3 pressureDirection, float contactDistance) { }

	public override void Update(ITick tick) { }

}

