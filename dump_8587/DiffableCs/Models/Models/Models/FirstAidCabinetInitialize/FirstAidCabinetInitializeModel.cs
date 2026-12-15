namespace Models.Models.FirstAidCabinetInitialize;

public class FirstAidCabinetInitializeModel
{
	private readonly FirstAidCabinetModel _model; //Field offset: 0x10
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x18
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x20

	public FirstAidCabinetInitializeModel(FirstAidCabinetModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(int entityId, WorldEntitiesModel worldEntitiesModel, FirstAidCabinetDescription description, OrientedPoint orientedPoint, PhysicsSceneModel physicsSceneModel) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

}

