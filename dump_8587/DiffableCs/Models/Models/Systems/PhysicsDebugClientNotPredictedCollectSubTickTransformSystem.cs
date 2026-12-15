namespace Models.Systems;

public class PhysicsDebugClientNotPredictedCollectSubTickTransformSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly List<CarModel> _notPredictedCars; //Field offset: 0x18
	private readonly List<HelicopterModel> _notPredictedHelicopters; //Field offset: 0x20
	private readonly List<BattleCharacterModel> _notPredictedBattleCharacters; //Field offset: 0x28
	private readonly List<KinematicObjectsControllerModel> _notPredictedKinematicObjectsControllers; //Field offset: 0x30
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40

	public PhysicsDebugClientNotPredictedCollectSubTickTransformSystem(PhysicsSceneModel physicsSceneModel, List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, List<BattleCharacterModel> notPredictedBattleCharacters, List<KinematicObjectsControllerModel> notPredictedKinematicObjectsControllers, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	public override void Update(ITick tick) { }

}

