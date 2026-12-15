namespace Game.Battle.PhysicsDebug.View.BattleCharacter;

public struct PhysicsDebugBattleCharacterWaterView
{
	[Space]
	public bool WaterFoundBySphereCast; //Field offset: 0x0
	public int WaterZoneEntityIdBySphereCast; //Field offset: 0x4
	public float WaterZoneSurfacePlaneDistanceBySphereCast; //Field offset: 0x8
	[Space]
	public bool WaterFoundByCollision; //Field offset: 0xC
	public int WaterZoneEntityIdByCollision; //Field offset: 0x10
	public float WaterZoneSurfacePlaneDistanceByCollision; //Field offset: 0x14
	[Space]
	public bool WaterFound; //Field offset: 0x18
	public float WaterZoneSurfacePlaneDistance; //Field offset: 0x1C

}

