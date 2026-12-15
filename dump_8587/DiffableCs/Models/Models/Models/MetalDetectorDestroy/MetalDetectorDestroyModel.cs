namespace Models.Models.MetalDetectorDestroy;

public class MetalDetectorDestroyModel
{
	private readonly MetalDetectorModel _metalDetectorModel; //Field offset: 0x10
	private readonly List<PhysicsBodyId> _colliderBodyIds; //Field offset: 0x18

	public MetalDetectorDestroyModel(MetalDetectorModel metalDetectorModel, List<PhysicsBodyId> colliderBodyIds) { }

	public void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

