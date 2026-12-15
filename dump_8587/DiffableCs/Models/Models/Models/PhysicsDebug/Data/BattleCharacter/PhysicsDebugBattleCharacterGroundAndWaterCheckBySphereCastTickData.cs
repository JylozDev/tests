namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData
{
	public CharacterControllerStateDescription CharacterState; //Field offset: 0x10
	public bool IsGroundAndWaterCheckState; //Field offset: 0x18
	public Vector3 SphereCastFrom; //Field offset: 0x1C
	public Vector3 SphereCastDirection; //Field offset: 0x28
	public float SphereCastLengthDefault; //Field offset: 0x34
	public float SphereCastRadiusDefault; //Field offset: 0x38
	public float SphereCastLengthVsCharacter; //Field offset: 0x3C
	public float SphereCastRadiusVsCharacter; //Field offset: 0x40
	public bool GroundFound; //Field offset: 0x44
	public Vector3 GroundContactPosition; //Field offset: 0x48
	public Vector3 GroundContactNormal; //Field offset: 0x54
	public float GroundContactDistance; //Field offset: 0x60
	public byte GroundContactSurfaceType; //Field offset: 0x64
	public bool WaterFound; //Field offset: 0x65
	public Vector3 WaterContactPosition; //Field offset: 0x68
	public Vector3 WaterContactNormal; //Field offset: 0x74
	public float WaterContactDistance; //Field offset: 0x80
	public byte WaterContactSurfaceType; //Field offset: 0x84
	public float WaterSurfacePlaneDistance; //Field offset: 0x88

	public PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData() { }

	public void Clear() { }

	public void CopyFrom(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData source) { }

}

