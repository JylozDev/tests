namespace Models.Models.BuildingDestroy;

public class BuildingDestroyModel
{
	private readonly List<PhysicsBodyId> _cameraBodies; //Field offset: 0x10
	private readonly List<PhysicsBodyId> _vigilantNpcsBodies; //Field offset: 0x18
	private readonly List<PhysicsBodyId> _triggerZoneBodies; //Field offset: 0x20
	private readonly List<CollidersIdData> _staticLootCollidersIdData; //Field offset: 0x28
	private readonly List<CollidersIdData> _randomLootCollidersIdData; //Field offset: 0x30
	private readonly Pool<CollidersIdData> _collidersIdDataPool; //Field offset: 0x38
	private readonly List<AccessEntityModel> _accessEntities; //Field offset: 0x40

	public BuildingDestroyModel(List<PhysicsBodyId> cameraBodies, List<PhysicsBodyId> vigilantNpcsBodies, List<PhysicsBodyId> triggerZoneBodies, List<CollidersIdData> staticLootCollidersIdData, List<CollidersIdData> randomLootCollidersIdData, Pool<CollidersIdData> collidersIdDataPool, List<AccessEntityModel> accessEntities) { }

	public void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyAccessEntities(PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyCameras(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public void DestroyRandomLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyStaticLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyVigilantNpcs(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

