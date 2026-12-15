namespace Models.Physics.BVHTree;

public struct BVHTreeNode
{
	public float MinX; //Field offset: 0x0
	public float MinY; //Field offset: 0x4
	public float MinZ; //Field offset: 0x8
	public float MaxX; //Field offset: 0xC
	public float MaxY; //Field offset: 0x10
	public float MaxZ; //Field offset: 0x14
	public int Parent; //Field offset: 0x18
	public int Child1; //Field offset: 0x1C
	public int Child2; //Field offset: 0x20
	public int UserData; //Field offset: 0x24

}

