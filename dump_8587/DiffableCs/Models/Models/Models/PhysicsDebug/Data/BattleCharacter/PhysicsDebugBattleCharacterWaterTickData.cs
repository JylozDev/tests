namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugBattleCharacterWaterTickData
{
	public bool WaterFoundBySphereCast; //Field offset: 0x10
	public int WaterZoneEntityIdBySphereCast; //Field offset: 0x14
	public float WaterZoneSurfacePlaneDistanceBySphereCast; //Field offset: 0x18
	public bool WaterFoundByCollision; //Field offset: 0x1C
	public int WaterZoneEntityIdByCollision; //Field offset: 0x20
	public float WaterZoneSurfacePlaneDistanceByCollision; //Field offset: 0x24
	public bool WaterFound; //Field offset: 0x28
	public float WaterZoneSurfacePlaneDistance; //Field offset: 0x2C

	public PhysicsDebugBattleCharacterWaterTickData() { }

	public void Clear() { }

	public void CopyFrom(PhysicsDebugBattleCharacterWaterTickData source) { }

}

