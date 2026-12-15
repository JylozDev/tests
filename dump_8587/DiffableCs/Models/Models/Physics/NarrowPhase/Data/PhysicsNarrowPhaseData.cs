namespace Models.Physics.NarrowPhase.Data;

public class PhysicsNarrowPhaseData
{
	public NarrowPhaseMultiShapeBodyCache[] MultiShapeBodyCache; //Field offset: 0x10
	public ManifoldPoint[] PCMOldManifolds; //Field offset: 0x18
	public NarrowPhaseContactPointInfo[] PCMOldInfos; //Field offset: 0x20
	public ManifoldPoint[] PCMNewManifolds; //Field offset: 0x28
	public NarrowPhaseContactPointInfo[] PCMNewInfos; //Field offset: 0x30

	public PhysicsNarrowPhaseData() { }

}

