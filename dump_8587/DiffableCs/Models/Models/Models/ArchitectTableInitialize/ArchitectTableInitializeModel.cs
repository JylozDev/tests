namespace Models.Models.ArchitectTableInitialize;

public class ArchitectTableInitializeModel
{
	private readonly ArchitectTableModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreRigidBodies; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public ArchitectTableInitializeModel(ArchitectTableModel model, HashSet<PhysicsBodyId> interactIgnoreRigidBodies, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel) { }

}

