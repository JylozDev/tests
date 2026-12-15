namespace Models.Systems;

public class PhysicsDebugCollectClientNotPredictedEntitiesSystem : System<Int32>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly List<CarModel> _notPredictedCars; //Field offset: 0x40
	private readonly List<HelicopterModel> _notPredictedHelicopters; //Field offset: 0x48
	private readonly List<BattleCharacterModel> _notPredictedBattleCharacters; //Field offset: 0x50
	private readonly List<KinematicObjectsControllerModel> _notPredictedKinematicObjectsControllers; //Field offset: 0x58
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x60
	private readonly HashSet<Int32> _predictedEntities; //Field offset: 0x68

	public PhysicsDebugCollectClientNotPredictedEntitiesSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, List<BattleCharacterModel> notPredictedBattleCharacters, List<KinematicObjectsControllerModel> notPredictedKinematicObjectsControllers, WorldEntitiesModel worldEntitiesModel) { }

	protected virtual void Tick(ITick tick) { }

}

