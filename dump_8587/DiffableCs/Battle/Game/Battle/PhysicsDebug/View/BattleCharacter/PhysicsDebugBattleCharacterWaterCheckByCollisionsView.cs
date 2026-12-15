namespace Game.Battle.PhysicsDebug.View.BattleCharacter;

public struct PhysicsDebugBattleCharacterWaterCheckByCollisionsView
{
	[Space]
	public string CharacterState; //Field offset: 0x0
	public bool IsWaterCheckState; //Field offset: 0x8
	[Space]
	public Vector3 BodyPosition; //Field offset: 0xC
	public float CapsuleLength; //Field offset: 0x18
	public float CapsuleRadius; //Field offset: 0x1C
	[Space]
	public bool WaterFound; //Field offset: 0x20
	public int WaterEntityId; //Field offset: 0x24
	public float WaterSurfacePlaneDistance; //Field offset: 0x28
	[Header("Debug Draw Settings")]
	[Space]
	public bool ShowPhysicsState; //Field offset: 0x2C

	[IsReadOnly]
	public void OnDrawGizmos() { }

}

