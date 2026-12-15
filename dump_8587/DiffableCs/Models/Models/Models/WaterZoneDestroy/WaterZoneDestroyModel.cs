namespace Models.Models.WaterZoneDestroy;

public class WaterZoneDestroyModel
{
	private readonly WaterZoneModel _model; //Field offset: 0x10
	private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel; //Field offset: 0x18

	public WaterZoneDestroyModel(WaterZoneModel model, DescriptionModel<WaterZoneEntityDescription> descriptionModel) { }

	public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyModel(WorldEntitiesModel worldEntitiesModel) { }

	private void DestroyPhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

