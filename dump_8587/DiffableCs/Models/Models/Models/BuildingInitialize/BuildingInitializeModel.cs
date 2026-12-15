namespace Models.Models.BuildingInitialize;

public class BuildingInitializeModel
{
	private readonly LocationBuildingDescription _locationBuildingDescription; //Field offset: 0x10
	private readonly CamerasModel _camerasModel; //Field offset: 0x18
	private readonly List<PhysicsBodyId> _cameraBodies; //Field offset: 0x20
	private readonly VigilantNpcsModel _vigilantNpcsModel; //Field offset: 0x28
	private readonly List<PhysicsBodyId> _triggerZoneBodies; //Field offset: 0x30
	private readonly List<PhysicsBodyId> _vigilantNpcsBodies; //Field offset: 0x38
	private readonly IEnumerable<StaticLootObjectModel> _staticLootObjectModels; //Field offset: 0x40
	private readonly List<CollidersIdData> _staticLootCollidersIdData; //Field offset: 0x48
	private readonly IEnumerable<RandomLootObjectModel> _randomLootObjectModels; //Field offset: 0x50
	private readonly List<CollidersIdData> _randomLootCollidersIdData; //Field offset: 0x58
	private readonly Pool<CollidersIdData> _collidersIdDataPool; //Field offset: 0x60
	private readonly List<AccessEntityModel> _accessEntities; //Field offset: 0x68
	private readonly PhysicsMaterialConfig _physicsMaterialConfig; //Field offset: 0x70

	public BuildingInitializeModel(LocationBuildingDescription locationBuildingDescription, CamerasModel camerasModel, List<PhysicsBodyId> cameraBodies, List<PhysicsBodyId> vigilantNpcsBodies, VigilantNpcsModel vigilantNpcsModel, List<PhysicsBodyId> triggerZoneBodies, IEnumerable<StaticLootObjectModel> staticLootObjectModels, List<CollidersIdData> staticLootCollidersIdData, IEnumerable<RandomLootObjectModel> randomLootObjectModels, List<CollidersIdData> randomLootCollidersIdData, Pool<CollidersIdData> collidersIdDataPool, List<AccessEntityModel> accessEntities) { }

	private PhysicsBodyId AddTrigger(in OBB zoneObb, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void InitAccessEntities(PhysicsBodiesModel physicsBodiesModel) { }

	private void InitCameras(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public void InitializeRandomLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void InitStaticLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void InitVigilantNpcs(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

