namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData
{
	public CharacterControllerStateDescription CharacterState; //Field offset: 0x10
	public bool IsWaterCheckState; //Field offset: 0x18
	public Vector3 BodyPosition; //Field offset: 0x1C
	public float CapsuleLength; //Field offset: 0x28
	public float CapsuleRadius; //Field offset: 0x2C
	public bool WaterFound; //Field offset: 0x30
	public int WaterEntityId; //Field offset: 0x34
	public float WaterSurfacePlaneDistance; //Field offset: 0x38

	public PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData() { }

	public void Clear() { }

	public void CopyFrom(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData source) { }

}

