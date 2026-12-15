namespace Models.Systems;

public class PhysicsDebugEntitiesTickInitializeSystem : System<Int32>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40
	private readonly List<CarModel> _notPredictedCars; //Field offset: 0x48
	private readonly List<HelicopterModel> _notPredictedHelicopters; //Field offset: 0x50
	private readonly List<BattleCharacterModel> _notPredictedBattleCharacters; //Field offset: 0x58
	private readonly List<KinematicObjectsControllerModel> _notPredictedKinematicObjectsControllers; //Field offset: 0x60
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x68
	private readonly Dictionary<Int32, HelicopterModel> _helicopters; //Field offset: 0x70
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x78
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x80

	public PhysicsDebugEntitiesTickInitializeSystem(WorldEntitiesModel worldEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, List<BattleCharacterModel> notPredictedBattleCharacters, List<KinematicObjectsControllerModel> notPredictedKinematicObjectsControllers) { }

	protected virtual void Tick(ITick tick) { }

}

