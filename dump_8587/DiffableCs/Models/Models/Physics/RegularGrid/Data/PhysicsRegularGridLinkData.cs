namespace Models.Physics.RegularGrid.Data;

public struct PhysicsRegularGridLinkData
{
	public int NodePtr; //Field offset: 0x0
	public int ItemPtr; //Field offset: 0x4
	public int PrevItemInNodeLinkPtr; //Field offset: 0x8
	public int NextItemInNodeLinkPtr; //Field offset: 0xC
	public int PrevNodeInItemPtr; //Field offset: 0x10
	public int NextNodeInItemPtr; //Field offset: 0x14

}

