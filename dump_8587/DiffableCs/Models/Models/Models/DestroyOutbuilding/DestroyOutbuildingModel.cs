namespace Models.Models.DestroyOutbuilding;

public class DestroyOutbuildingModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly OutbuildingSlotDescription _outbuildingSlotDescription; //Field offset: 0x18
	private readonly OutbuildingModel _model; //Field offset: 0x20

	public DestroyOutbuildingModel(OutbuildingModel model, OutbuildingSlotDescription outbuildingSlotDescription, PlotModel plotModel) { }

	public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

