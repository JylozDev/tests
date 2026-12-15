namespace Game.Battle.PhysicsDebug.View.BattleCharacter;

public struct PhysicsDebugBattleCharacterHeightAboveWaterView
{
	[Space]
	public bool WaterFound; //Field offset: 0x0
	[Space]
	public Vector3 BodyPosition; //Field offset: 0x4
	public float CapsuleLength; //Field offset: 0x10
	public float CapsuleRadius; //Field offset: 0x14
	[Space]
	public float CharacterCapsuleLength; //Field offset: 0x18
	public float CharacterCapsuleRadius; //Field offset: 0x1C
	[Space]
	public float WaterZoneSurfacePlaneDistance; //Field offset: 0x20
	public float CharacterTopPointY; //Field offset: 0x24
	public float CharacterHeightAboveWater; //Field offset: 0x28
	[Space]
	public bool EnteredDeepWaterByCrouch; //Field offset: 0x2C
	public bool CharacterHeightAboveWaterChangedByCrouch; //Field offset: 0x2D
	public float CharacterHeightAboveWaterByCrouch; //Field offset: 0x30
	[Space]
	public bool EnteredDeepWaterByKnockout; //Field offset: 0x34
	[Space]
	public float CharacterHeightAboveWaterResult; //Field offset: 0x38
	[Header("Debug Draw Settings")]
	[Space]
	public bool ShowPhysicsState; //Field offset: 0x3C
	public bool ShowCharacterCapsuleState; //Field offset: 0x3D
	[Space]
	public bool ShowBaseCharacterHeightAboveWater; //Field offset: 0x3E
	public bool ShowResultCharacterHeightAboveWater; //Field offset: 0x3F

	[IsReadOnly]
	public void OnDrawGizmos() { }

}

