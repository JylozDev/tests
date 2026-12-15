namespace Models.Models.DestroyMainBuilding;

public class DestroyMainBuildingModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly DescriptionModel<LocationMainBuildingDescription> _descriptionModel; //Field offset: 0x18
	private readonly Dictionary<PlotContainerDescription, PlotContainerModel> _plotContainers; //Field offset: 0x20

	public DestroyMainBuildingModel(PlotModel plotModel, DescriptionModel<LocationMainBuildingDescription> descriptionModel, Dictionary<PlotContainerDescription, PlotContainerModel> plotContainers) { }

	public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

