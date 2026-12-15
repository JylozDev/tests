namespace Utils.Constraints.Data.Constraints;

public struct AimConstraintData
{
	[ReadOnly]
	public float3x3 InitRotationMatrix; //Field offset: 0x0
	[ReadOnly]
	public int UpReferenceEntityId; //Field offset: 0x24
	[ReadOnly]
	public float3 UpReferenceLocalVector; //Field offset: 0x28
	[ReadOnly]
	public int ConstraintEntityId; //Field offset: 0x34
	[ReadOnly]
	public int TargetEntityId; //Field offset: 0x38
	[ReadOnly]
	public quaternion RotationOffset; //Field offset: 0x3C

}

