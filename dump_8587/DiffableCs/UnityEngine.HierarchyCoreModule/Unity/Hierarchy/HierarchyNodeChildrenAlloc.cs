namespace Unity.Hierarchy;

internal struct HierarchyNodeChildrenAlloc
{
	public HierarchyNode* Ptr; //Field offset: 0x0
	public int Size; //Field offset: 0x8
	public int Capacity; //Field offset: 0xC
	public int ControlBit; //Field offset: 0x10
	public int NullCount; //Field offset: 0x14
	public int Reserved0; //Field offset: 0x18
	public int Reserved1; //Field offset: 0x1C

}

