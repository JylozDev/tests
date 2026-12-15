namespace Utils.Constraints.Data.Constraints;

public struct LookAtConstraintData
{
	[ReadOnly]
	public int ConstraintEntityId; //Field offset: 0x0
	[ReadOnly]
	public int TargetEntityId; //Field offset: 0x4
	[ReadOnly]
	public quaternion RotationOffset; //Field offset: 0x8

}

