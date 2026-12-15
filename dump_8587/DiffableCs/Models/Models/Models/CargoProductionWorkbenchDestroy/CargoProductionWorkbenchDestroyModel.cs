namespace Models.Models.CargoProductionWorkbenchDestroy;

public class CargoProductionWorkbenchDestroyModel
{
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public CargoProductionWorkbenchDestroyModel(CargoProductionWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	private void DestroyPhysics(PhysicsSceneModel physicsSceneModel) { }

	public void DestroyPlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel) { }

}

