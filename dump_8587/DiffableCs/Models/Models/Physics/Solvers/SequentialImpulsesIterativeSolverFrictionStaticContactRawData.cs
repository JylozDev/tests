namespace Models.Physics.Solvers;

public struct SequentialImpulsesIterativeSolverFrictionStaticContactRawData
{
	public int BodyIndex1; //Field offset: 0x0
	public float3 WorldPositionOnA; //Field offset: 0x4
	public float3 WorldNormalOnB; //Field offset: 0x10
	public int StaticContactRawIndex; //Field offset: 0x1C
	public float Friction; //Field offset: 0x20

}

