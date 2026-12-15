namespace Models.Physics.Solvers;

public struct SequentialImpulsesIterativeSolverDynamicContactRawData
{
	public int BodyIndex1; //Field offset: 0x0
	public int BodyIndex2; //Field offset: 0x4
	public float3 WorldPositionOnA; //Field offset: 0x8
	public float3 WorldPositionOnB; //Field offset: 0x14
	public float3 WorldNormalOnB; //Field offset: 0x20
	public float Distance; //Field offset: 0x2C
	public float ErrorCorrection; //Field offset: 0x30
	public float Restitution; //Field offset: 0x34

}

