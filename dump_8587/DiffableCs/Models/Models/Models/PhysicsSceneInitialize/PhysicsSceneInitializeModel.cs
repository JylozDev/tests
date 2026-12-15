namespace Models.Models.PhysicsSceneInitialize;

public class PhysicsSceneInitializeModel
{

	public PhysicsSceneInitializeModel() { }

	private PhysicsSceneContext BuildPhysicsSceneContext(PhysicsSceneSettingsDescription settings, float gameTickDeltaTime, int physicsTicksCountPerGameTick) { }

	public void Free(PhysicsSceneModel physicsSceneModel) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, IPhysicsSpatialStructSettings spatialStructSettings, PhysicsSceneSettingsDescription settings, float gameTickDeltaTime, int physicsTicksCountPerGameTick) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsData preInitializedPhysicsData, PhysicsSceneSettingsDescription settings, float gameTickDeltaTime, int physicsTicksCountPerGameTick) { }

	private void InitPhysicsData(PhysicsData physicsData, PhysicsSceneContext context, IPhysicsSpatialStructSettings spatialStructSettings) { }

}

