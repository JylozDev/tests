namespace Game.Battle.PhysicsDebug.View.BattleCharacter;

public struct PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastView
{
	[Space]
	public string CharacterState; //Field offset: 0x0
	public bool IsGroundAndWaterCheckState; //Field offset: 0x8
	[Space]
	public Vector3 SphereCastFrom; //Field offset: 0xC
	public Vector3 SphereCastDirection; //Field offset: 0x18
	public float SphereCastLengthDefault; //Field offset: 0x24
	public float SphereCastRadiusDefault; //Field offset: 0x28
	public float SphereCastLengthVsCharacter; //Field offset: 0x2C
	public float SphereCastRadiusVsCharacter; //Field offset: 0x30
	[Space]
	public bool GroundFound; //Field offset: 0x34
	public Vector3 GroundContactPosition; //Field offset: 0x38
	public Vector3 GroundContactNormal; //Field offset: 0x44
	public float GroundContactDistance; //Field offset: 0x50
	public byte GroundContactSurfaceType; //Field offset: 0x54
	[Space]
	public bool WaterFound; //Field offset: 0x55
	public Vector3 WaterContactPosition; //Field offset: 0x58
	public Vector3 WaterContactNormal; //Field offset: 0x64
	public float WaterContactDistance; //Field offset: 0x70
	public byte WaterContactSurfaceType; //Field offset: 0x74
	public float WaterSurfacePlaneDistance; //Field offset: 0x78
	[Header("Debug Draw Settings")]
	[Space]
	public bool ShowRawSphereCastDefault; //Field offset: 0x7C
	public bool ShowRawSphereCastVsCharacter; //Field offset: 0x7D
	public bool ShowSphereCastGroundHitDefault; //Field offset: 0x7E
	public bool ShowSphereCastGroundHitVsCharacter; //Field offset: 0x7F
	public bool ShowSphereCastWaterHit; //Field offset: 0x80

	[IsReadOnly]
	private void DrawGizmosSphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, bool hasContact, in Vector3 contactPosition, in Vector3 contactNormal, Color color, float alpha, Color contactColor) { }

	[IsReadOnly]
	public void OnDrawGizmos() { }

}

