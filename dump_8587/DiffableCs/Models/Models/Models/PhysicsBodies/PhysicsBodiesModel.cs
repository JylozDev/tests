namespace Models.Models.PhysicsBodies;

public class PhysicsBodiesModel
{
	private readonly Dictionary<PhysicsBodyId, Int32> _bodyIdToEntityId; //Field offset: 0x10
	private readonly Dictionary<PhysicsBodyId, BattleCharacterModel> _battleCharacters; //Field offset: 0x18
	private readonly Dictionary<PhysicsBodyId, DoorModel> _doors; //Field offset: 0x20
	private readonly Dictionary<PhysicsBodyId, KinematicObjectsControllerModel> _kinematicObjectControllers; //Field offset: 0x28
	private readonly Dictionary<PhysicsBodyId, VehicleModel> _vehicles; //Field offset: 0x30
	private readonly Dictionary<PhysicsBodyId, CarModel> _cars; //Field offset: 0x38
	private readonly Dictionary<PhysicsBodyId, HelicopterModel> _helicopters; //Field offset: 0x40
	private readonly Dictionary<PhysicsBodyId, BreakableColliderSetModel> _breakableColliderSetModels; //Field offset: 0x48
	private readonly Dictionary<PhysicsBodyId, CameraModel> _cameras; //Field offset: 0x50
	private readonly Dictionary<PhysicsBodyId, VigilantNpcModel> _vigilantNpcs; //Field offset: 0x58
	private readonly Dictionary<PhysicsBodyId, StorageBoxModel> _storages; //Field offset: 0x60
	private readonly Dictionary<PhysicsBodyId, Int32> _hideObjects; //Field offset: 0x68
	private readonly Dictionary<PhysicsBodyId, Int32> _staticVehicles; //Field offset: 0x70
	private readonly Dictionary<PhysicsBodyId, ILootObjectModel> _lootObjects; //Field offset: 0x78
	private readonly Dictionary<PhysicsBodyId, WaterZoneModel> _waterZones; //Field offset: 0x80
	private readonly Dictionary<PhysicsBodyId, DamageZoneModel> _damageZones; //Field offset: 0x88
	private readonly Dictionary<PhysicsBodyId, WindowBlindsModel> _windowBlindsByAffectedBodies; //Field offset: 0x90
	private readonly Dictionary<PhysicsBodyId, AccessEntityModel> _accessEntities; //Field offset: 0x98
	private readonly HashSet<PhysicsBodyId> _triggers; //Field offset: 0xA0

	public PhysicsBodiesModel() { }

	public void AddAccessEntity(PhysicsBodyId bodyId, AccessEntityModel accessEntityModel) { }

	public void AddBattleCharacter(PhysicsBodyId bodyId, BattleCharacterModel battleCharacterModel) { }

	public void AddBreakableColliderSet(PhysicsBodyId bodyId, BreakableColliderSetModel breakableColliderSetModel) { }

	public void AddBuildingZone(PhysicsBodyId bodyId) { }

	public void AddCamera(PhysicsBodyId bodyId, CameraModel cameraModel) { }

	public void AddCar(PhysicsBodyId bodyId, CarModel carModel) { }

	public void AddDamageZone(PhysicsBodyId bodyId, DamageZoneModel damageZone) { }

	public void AddDoor(PhysicsBodyId bodyId, DoorModel doorModel) { }

	public void AddHelicopter(PhysicsBodyId bodyId, HelicopterModel helicopterModel) { }

	public void AddHideObject(PhysicsBodyId bodyId, int entityId) { }

	public void AddKinematicObjectsController(PhysicsBodyId bodyId, KinematicObjectsControllerModel kinematicObjectsControllerModel) { }

	public void AddLootObject(PhysicsBodyId bodyId, ILootObjectModel lootObjectModel) { }

	public void AddMetalDetector(PhysicsBodyId bodyId, MetalDetectorModel metalDetectorModel) { }

	public void AddMetalDetectorDetectArea(PhysicsBodyId bodyId) { }

	public void AddPlotContainer(PhysicsBodyId bodyId, PlotContainerModel plotContainerModel) { }

	public void AddStaticVehicle(PhysicsBodyId bodyId, int entityId) { }

	public void AddStorageBox(PhysicsBodyId bodyId, StorageBoxModel model) { }

	public void AddVehicle(PhysicsBodyId bodyId, VehicleModel vehicleModel) { }

	public void AddVigilantNpc(PhysicsBodyId bodyId, VigilantNpcModel vigilantNpcModel) { }

	public void AddWaterZone(PhysicsBodyId bodyId, WaterZoneModel waterZone) { }

	public void AddWindowBlindsAffectedBody(PhysicsBodyId bodyId, WindowBlindsModel windowBlinds) { }

	public void Clear() { }

	public bool IsTrigger(PhysicsBodyId bodyId) { }

	public void Remove(PhysicsBodyId bodyId) { }

	public void RemoveAccessEntity(PhysicsBodyId bodyId) { }

	public void RemoveBattleCharacter(PhysicsBodyId bodyId) { }

	public void RemoveBreakableColliderSet(PhysicsBodyId bodyId) { }

	public void RemoveBuildingZone(PhysicsBodyId bodyId) { }

	public void RemoveCamera(PhysicsBodyId bodyId) { }

	public void RemoveCar(PhysicsBodyId bodyId) { }

	public void RemoveDamageZone(PhysicsBodyId bodyId) { }

	public void RemoveDoor(PhysicsBodyId bodyId) { }

	public void RemoveHelicopter(PhysicsBodyId bodyId) { }

	public void RemoveHideObject(PhysicsBodyId bodyId) { }

	public void RemoveKinematicObjectsController(PhysicsBodyId bodyId) { }

	public void RemoveLootObject(PhysicsBodyId bodyId) { }

	public void RemoveMetalDetector(PhysicsBodyId bodyId) { }

	public void RemoveMetalDetectorDetectArea(PhysicsBodyId bodyId) { }

	public void RemovePlotContainer(PhysicsBodyId bodyId) { }

	public void RemoveStaticVehicle(PhysicsBodyId bodyId) { }

	public void RemoveStorageBox(PhysicsBodyId bodyId) { }

	public void RemoveVehicle(PhysicsBodyId bodyId) { }

	public void RemoveVigilantNpc(PhysicsBodyId bodyId) { }

	public void RemoveWaterZone(PhysicsBodyId bodyId) { }

	public void RemoveWindowBlindsAffectedBody(PhysicsBodyId bodyId) { }

	public bool TryGetAccessEntity(PhysicsBodyId bodyId, out AccessEntityModel accessEntityModel) { }

	public bool TryGetBattleCharacter(PhysicsBodyId bodyId, out BattleCharacterModel battleCharacterModel) { }

	public bool TryGetBreakableColliderSet(PhysicsBodyId bodyId, out BreakableColliderSetModel breakableColliderSetModel) { }

	public bool TryGetCamera(PhysicsBodyId bodyId, out CameraModel cameraModel) { }

	public bool TryGetCar(PhysicsBodyId bodyId, out CarModel carModel) { }

	public bool TryGetDamageZone(PhysicsBodyId bodyId, out DamageZoneModel damageZone) { }

	public bool TryGetDoor(PhysicsBodyId bodyId, out DoorModel doorModel) { }

	public bool TryGetEntityId(PhysicsBodyId bodyId, out int entityId) { }

	public bool TryGetHelicopter(PhysicsBodyId bodyId, out HelicopterModel helicopterModel) { }

	public bool TryGetHideObject(PhysicsBodyId bodyId, out int entityId) { }

	public bool TryGetKinematicObjectsController(PhysicsBodyId bodyId, out KinematicObjectsControllerModel kinematicObjectsControllerModel) { }

	public bool TryGetLootObject(PhysicsBodyId bodyId, out ILootObjectModel lootObjectModel) { }

	public bool TryGetStaticVehicle(PhysicsBodyId bodyId, out int entityId) { }

	public bool TryGetStorageBox(PhysicsBodyId bodyId, out StorageBoxModel model) { }

	public bool TryGetVehicle(PhysicsBodyId bodyId, out VehicleModel vehicleModel) { }

	public bool TryGetVigilantNpc(PhysicsBodyId bodyId, out VigilantNpcModel vigilantNpcModel) { }

	public bool TryGetWaterZone(PhysicsBodyId bodyId, out WaterZoneModel waterZone) { }

	public bool TryGetWindowBlindsByAffectedBody(PhysicsBodyId bodyId, out WindowBlindsModel windowBlinds) { }

}

