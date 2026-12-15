namespace Utils.Constraints.Data;

public struct ConstraintEntityData
{
	public float3 Position; //Field offset: 0x0
	public quaternion Orientation; //Field offset: 0xC
	public bool PositionChanged; //Field offset: 0x1C
	public bool OrientationChanged; //Field offset: 0x1D

}

