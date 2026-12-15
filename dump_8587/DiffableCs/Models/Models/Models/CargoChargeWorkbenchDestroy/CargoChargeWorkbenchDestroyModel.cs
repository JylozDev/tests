namespace Models.Models.CargoChargeWorkbenchDestroy;

public class CargoChargeWorkbenchDestroyModel
{
	private readonly CargoChargeWorkbenchModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public CargoChargeWorkbenchDestroyModel(CargoChargeWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel) { }

	private void DestroyModel(WorldEntitiesModel worldEntitiesModel) { }

	private void DestroyPhysics(PhysicsSceneModel physicsSceneModel) { }

}

