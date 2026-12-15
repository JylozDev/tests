namespace Models.Physics.Solvers;

public struct SequentialImpulsesIterativeSolverDistanceNormalConstraintRawData
{
	public int BodyIndex; //Field offset: 0x0
	public float3 PositionOffset; //Field offset: 0x4
	public float3 PlanePoint; //Field offset: 0x10
	public float3 PlaneNormal; //Field offset: 0x1C
	public float Distance; //Field offset: 0x28
	public float ErrorCorrection; //Field offset: 0x2C

}

