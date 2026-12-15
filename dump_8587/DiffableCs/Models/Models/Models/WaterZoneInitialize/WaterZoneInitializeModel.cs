namespace Models.Models.WaterZoneInitialize;

public class WaterZoneInitializeModel
{
	private readonly WaterZoneModel _model; //Field offset: 0x10
	private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel; //Field offset: 0x18

	public WaterZoneInitializeModel(WaterZoneModel model, DescriptionModel<WaterZoneEntityDescription> descriptionModel) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, WaterZoneEntityDescription description, in Vector3 parentPosition, in Quaternion parentOrientation) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WaterZoneEntityDescription description, in Vector3 parentPosition, in Quaternion parentOrientation) { }

}

