namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugBattleCharacterHeightAboveWaterTickData
{
	public bool WaterFound; //Field offset: 0x10
	public Vector3 BodyPosition; //Field offset: 0x14
	public float CapsuleLength; //Field offset: 0x20
	public float CapsuleRadius; //Field offset: 0x24
	public float CharacterCapsuleLength; //Field offset: 0x28
	public float CharacterCapsuleRadius; //Field offset: 0x2C
	public float WaterZoneSurfacePlaneDistance; //Field offset: 0x30
	public float CharacterTopPointY; //Field offset: 0x34
	public float CharacterHeightAboveWater; //Field offset: 0x38
	public bool EnteredDeepWaterByCrouch; //Field offset: 0x3C
	public bool CharacterHeightAboveWaterChangedByCrouch; //Field offset: 0x3D
	public float CharacterHeightAboveWaterByCrouch; //Field offset: 0x40
	public bool EnteredDeepWaterByKnockout; //Field offset: 0x44
	public float CharacterHeightAboveWaterResult; //Field offset: 0x48

	public PhysicsDebugBattleCharacterHeightAboveWaterTickData() { }

	public void Clear() { }

	public void CopyFrom(PhysicsDebugBattleCharacterHeightAboveWaterTickData source) { }

}

