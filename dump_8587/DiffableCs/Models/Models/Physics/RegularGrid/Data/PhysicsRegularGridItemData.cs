namespace Models.Physics.RegularGrid.Data;

public struct PhysicsRegularGridItemData
{
	public int LinksPtr; //Field offset: 0x0
	public float MinX; //Field offset: 0x4
	public float MinY; //Field offset: 0x8
	public float MinZ; //Field offset: 0xC
	public float MaxX; //Field offset: 0x10
	public float MaxY; //Field offset: 0x14
	public float MaxZ; //Field offset: 0x18
	public int UserData; //Field offset: 0x1C
	public bool Used; //Field offset: 0x20
	public int NextUsedItem; //Field offset: 0x24

}

