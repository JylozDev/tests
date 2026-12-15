namespace Models.Physics.Solvers;

public struct SequentialImpulsesIterativeSolverStaticContactRawData
{
	public int BodyIndex1; //Field offset: 0x0
	public float3 WorldPositionOnA; //Field offset: 0x4
	public float3 WorldNormalOnB; //Field offset: 0x10
	public float Distance; //Field offset: 0x1C
	public float ErrorCorrection; //Field offset: 0x20
	public float Restitution; //Field offset: 0x24

}

