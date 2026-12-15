namespace Game.Battle.PhysicsDebug.View.BattleCharacter;

public class PhysicsDebugBattleCharacterView : MonoBehaviour
{
	public Vector3 LinearVelocity; //Field offset: 0x20
	public float LinearVelocityMagnitude; //Field offset: 0x2C
	[Space]
	public string MovementType; //Field offset: 0x30
	[Space]
	public Vector2 MoveInput; //Field offset: 0x38
	public Vector3 LookInput; //Field offset: 0x40
	[Space]
	public string AirVelocityYMovementType; //Field offset: 0x50
	public float AirVelocityY; //Field offset: 0x58
	public float AirIntegratedVelocityY; //Field offset: 0x5C
	[Space]
	public bool AirVelocityYChangeEvent; //Field offset: 0x60
	public float AirVelocityYChangeEventOldValue; //Field offset: 0x64
	public float AirVelocityYChangeEventNewValue; //Field offset: 0x68
	public bool VelocityYWaterSoftCollisionCorrection; //Field offset: 0x6C
	public float AirVelocityYChangeEventDiff; //Field offset: 0x70
	[Space]
	public bool AirVelocityYChangeByObstacleEvent; //Field offset: 0x74
	public float AirVelocityYChangeByObstacleEventOldValue; //Field offset: 0x78
	public float AirVelocityYChangeByObstacleEventNewValue; //Field offset: 0x7C
	public float AirVelocityYChangeByObstacleEventDiff; //Field offset: 0x80
	[Space]
	public bool FallDamageTrackActive; //Field offset: 0x84
	public float FallDamageTrackStartPositionY; //Field offset: 0x88
	public float FallDamageTrackStopDistance; //Field offset: 0x8C
	[Space]
	public PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastView GroundAndWaterCheckBySphereCastData; //Field offset: 0x90
	public PhysicsDebugBattleCharacterWaterView WaterData; //Field offset: 0x118
	public PhysicsDebugBattleCharacterHeightAboveWaterView HeightAboveWaterData; //Field offset: 0x138
	public PhysicsDebugBattleCharacterWaterCheckByCollisionsView WaterCheckByCollisionsData; //Field offset: 0x178
	public PhysicsDebugCharacterControllerInputVelocitySystemView CharacterControllerInputVelocitySystemData; //Field offset: 0x1A8
	[Space]
	public PhysicsDebugManifoldData ManifoldsData; //Field offset: 0x228
	[Space]
	public readonly PhysicsDebugManifoldPointsModel Manifolds; //Field offset: 0x250
	[Space]
	public IDisposableContent<BattleCharacterEntityView> BattleCharacterEntityView; //Field offset: 0x258

	public PhysicsDebugBattleCharacterView() { }

	private void OnDrawGizmosSelected() { }

}

