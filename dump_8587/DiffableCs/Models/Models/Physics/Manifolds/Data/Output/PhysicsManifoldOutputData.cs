namespace Models.Physics.Manifolds.Data.Output;

public class PhysicsManifoldOutputData
{
	private const int _startCapacity = 8; //Field offset: 0x0
	public readonly PhysicsListData<PhysicsContactManifoldTestOutputLinkData> ContactManifoldTestOutputLinks; //Field offset: 0x10
	public readonly PhysicsListData<ManifoldTestOutputPointer> ManifoldTestOutputPointers; //Field offset: 0x18
	public readonly PhysicsListData<ManifoldPoint> ManifoldPointsMemory; //Field offset: 0x20
	public readonly PhysicsListData<NarrowPhaseContactPointInfo> ManifoldInfoMemory; //Field offset: 0x28

	public PhysicsManifoldOutputData() { }

}

