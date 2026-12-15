namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugBattleCharacterTickData
{
	public readonly BattleCharacterConfig Config; //Field offset: 0x10
	public CharacterMovementType MovementType; //Field offset: 0x18
	public Vector2 MoveInput; //Field offset: 0x1C
	public Vector3 LookInput; //Field offset: 0x24
	public CharacterMovementType AirVelocityYMovementType; //Field offset: 0x30
	public float AirVelocityY; //Field offset: 0x34
	public float AirIntegratedVelocityY; //Field offset: 0x38
	public bool AirVelocityYChangeEvent; //Field offset: 0x3C
	public float AirVelocityYChangeEventOldValue; //Field offset: 0x40
	public float AirVelocityYChangeEventNewValue; //Field offset: 0x44
	public bool VelocityYWaterSoftCollisionCorrection; //Field offset: 0x48
	public bool AirVelocityYChangeByObstacleEvent; //Field offset: 0x49
	public float AirVelocityYChangeByObstacleEventOldValue; //Field offset: 0x4C
	public float AirVelocityYChangeByObstacleEventNewValue; //Field offset: 0x50
	public bool FallDamageTrackActive; //Field offset: 0x54
	public float FallDamageTrackStartPositionY; //Field offset: 0x58
	public float FallDamageTrackStopDistance; //Field offset: 0x5C
	public readonly PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData GroundAndWaterCheckBySphereCastData; //Field offset: 0x60
	public readonly PhysicsDebugBattleCharacterWaterTickData WaterData; //Field offset: 0x68
	public readonly PhysicsDebugBattleCharacterHeightAboveWaterTickData HeightAboveWaterData; //Field offset: 0x70
	public readonly PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData WaterCheckByCollisionsData; //Field offset: 0x78
	public readonly PhysicsDebugCharacterControllerInputVelocitySystemTickData CharacterControllerInputVelocitySystemData; //Field offset: 0x80
	public readonly PhysicsDebugBattleCharacterSubTickData[] SubTicks; //Field offset: 0x88

	public PhysicsDebugBattleCharacterTickData(BattleCharacterConfig config) { }

	public void Clear() { }

	public PhysicsDebugBattleCharacterTickData Copy() { }

}

