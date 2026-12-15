namespace Utils.Constraints.Data.Constraints;

public struct PositionConstraintData
{
	[ReadOnly]
	public int ConstraintEntityId; //Field offset: 0x0
	[ReadOnly]
	public int TargetEntityId; //Field offset: 0x4
	[ReadOnly]
	public float3 PositionOffset; //Field offset: 0x8

}

