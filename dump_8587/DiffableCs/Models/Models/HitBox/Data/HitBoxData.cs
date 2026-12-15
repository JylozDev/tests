namespace Models.HitBox.Data;

public struct HitBoxData
{
	public PhysicsBodyId BodyId; //Field offset: 0x0
	public int PartsStartPointer; //Field offset: 0x8
	public int PartsCount; //Field offset: 0xC
	public float MinX; //Field offset: 0x10
	public float MinY; //Field offset: 0x14
	public float MinZ; //Field offset: 0x18
	public float MaxX; //Field offset: 0x1C
	public float MaxY; //Field offset: 0x20
	public float MaxZ; //Field offset: 0x24
	public int PreviousHitBoxId; //Field offset: 0x28

}

