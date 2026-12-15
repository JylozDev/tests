namespace Models.Physics.Manifolds.Data.Input;

public class PhysicsManifoldTestsInputData
{
	private const int _startCapacity = 8; //Field offset: 0x0
	public readonly PhysicsListData<T> Inputs; //Field offset: 0x0
	public readonly PhysicsListData<NarrowPhaseContactPointInfo> ContactPointInfos; //Field offset: 0x0
	public readonly PhysicsListData<PhysicsManifoldTestsInputBodiesData> Bodies; //Field offset: 0x0
	public readonly PhysicsListData<PhysicsManifoldTestsInputInternalData> Internals; //Field offset: 0x0

	public PhysicsManifoldTestsInputData`1() { }

}

