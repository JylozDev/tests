namespace Models.Models.PhysicsAwakeObserver;

public class PhysicsAwakeObserverModel
{
	private readonly HashSet<PhysicsBodyId> _bakedBodies; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _runtimeBodies; //Field offset: 0x18

	public int ObserveBodiesCount
	{
		 get { } //Length: 72
	}

	public PhysicsAwakeObserverModel() { }

	public void Clear() { }

	public int get_ObserveBodiesCount() { }

	public bool IsMustAwake(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public bool IsObserveBody(PhysicsBodyId bodyId) { }

	public void StartObserve(PhysicsBodyId bodyId) { }

}

