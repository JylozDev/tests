namespace Models.Models.DestroyCompoundWall;

public class DestroyCompoundWallModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly DescriptionModel<LocationCompoundWallDescription> _descriptionModel; //Field offset: 0x18

	public DestroyCompoundWallModel(PlotModel plotModel, DescriptionModel<LocationCompoundWallDescription> descriptionModel) { }

	public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

