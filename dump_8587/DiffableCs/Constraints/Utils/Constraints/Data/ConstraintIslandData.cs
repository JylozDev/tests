namespace Utils.Constraints.Data;

public struct ConstraintIslandData
{
	[ReadOnly]
	public int HierarchyNodesStartIndex; //Field offset: 0x0
	[ReadOnly]
	public int HierarchyNodesCount; //Field offset: 0x4
	[ReadOnly]
	public int AimConstraintsStartIndex; //Field offset: 0x8
	[ReadOnly]
	public int AimConstraintsCount; //Field offset: 0xC
	[ReadOnly]
	public int PositionConstraintsStartIndex; //Field offset: 0x10
	[ReadOnly]
	public int PositionConstraintsCount; //Field offset: 0x14
	[ReadOnly]
	public int LookAtConstraintsStartIndex; //Field offset: 0x18
	[ReadOnly]
	public int LookAtConstraintsCount; //Field offset: 0x1C

}

