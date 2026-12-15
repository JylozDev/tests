namespace Models.Physics.RegularGrid.Data;

public class PhysicsRegularGridData
{
	public int NodesCountX; //Field offset: 0x10
	public int NodesCountY; //Field offset: 0x14
	public int NodesCountZ; //Field offset: 0x18
	public float StartX; //Field offset: 0x1C
	public float StartY; //Field offset: 0x20
	public float StartZ; //Field offset: 0x24
	public float NodeSize; //Field offset: 0x28
	public PhysicsRegularGridNodeData[] Nodes; //Field offset: 0x30
	public PhysicsLinkedListData<PhysicsRegularGridItemData> Items; //Field offset: 0x38
	public PhysicsLinkedListData<PhysicsRegularGridLinkData> Links; //Field offset: 0x40

	public PhysicsRegularGridData() { }

}

