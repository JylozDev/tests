namespace Models.Models.MetalDetectorInitialize;

public class MetalDetectorInitializeModel
{
	private readonly MetalDetectorModel _metalDetectorModel; //Field offset: 0x10
	private readonly List<PhysicsBodyId> _colliderBodyIds; //Field offset: 0x18

	public MetalDetectorInitializeModel(MetalDetectorModel metalDetectorModel, List<PhysicsBodyId> colliderBodyIds) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private static PhysicsBodyId PhysicsCreateTrigger(PhysicsSceneModel physicsSceneModel, Vector3 size, Vector3 position, Quaternion rotation) { }

}

