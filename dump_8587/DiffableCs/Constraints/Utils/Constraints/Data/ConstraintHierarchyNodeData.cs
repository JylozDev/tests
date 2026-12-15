namespace Utils.Constraints.Data;

public struct ConstraintHierarchyNodeData
{
	[ReadOnly]
	public int ParentNodeEntityId; //Field offset: 0x0
	[ReadOnly]
	public int NodeEntityId; //Field offset: 0x4
	[ReadOnly]
	public float3 LocalPosition; //Field offset: 0x8
	[ReadOnly]
	public quaternion LocalOrientation; //Field offset: 0x14

}

