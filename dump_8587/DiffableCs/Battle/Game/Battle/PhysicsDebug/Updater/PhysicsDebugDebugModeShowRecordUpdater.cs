namespace Game.Battle.PhysicsDebug.Updater;

public class PhysicsDebugDebugModeShowRecordUpdater : IUpdater
{
	private static readonly HashSet<Int32> ReusedEntityIdsSet; //Field offset: 0x0
	private readonly PhysicsDebugModel _model; //Field offset: 0x10
	private readonly PhysicsDebugView _view; //Field offset: 0x18
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x20
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x28
	private readonly CharacterSexesViewDescription _characterSexesViewDescription; //Field offset: 0x30
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private bool _lastDebugModeState; //Field offset: 0x40
	private int _lastRecordIndex; //Field offset: 0x44
	private int _lastRecordSubIndex; //Field offset: 0x48
	private readonly String[] _wheelsGameObjectNames; //Field offset: 0x50

	private static PhysicsDebugDebugModeShowRecordUpdater() { }

	public PhysicsDebugDebugModeShowRecordUpdater(PhysicsDebugModel model, PhysicsDebugView view, CarViewDescriptions carViewDescriptions, HelicopterViewDescriptions helicopterViewDescriptions, CharacterSexesViewDescription characterSexesViewDescription, WorldEntitiesModel worldEntitiesModel) { }

	private PhysicsDebugCarWheelView AddCarWheelToNewEntity(string wheelGameObjectName, Transform parent) { }

	private PhysicsDebugHelicopterWheelView AddHelicopterWheelToNewEntity(string wheelGameObjectName, Transform parent) { }

	private PhysicsDebugBattleCharacterView CreateBattleCharacter(Material material) { }

	private PhysicsDebugCarView CreateCar(CarDescription carDescription, Material material) { }

	private PhysicsDebugHelicopterView CreateHelicopter(HelicopterDescription helicopterDescription, Material material) { }

	private PhysicsDebugKinematicObjectsControllerView CreateKinematicObjectsController(int entityId, Color color) { }

	private PhysicsDebugBattleCharacterTickData FindBattleCharacterTickDataForEntityId(PhysicsDebugTickData data, int entityId) { }

	private PhysicsDebugCarTickData FindCarTickDataForEntityId(PhysicsDebugTickData data, int entityId) { }

	private PhysicsDebugHelicopterTickData FindHelicopterTickDataForEntityId(PhysicsDebugTickData data, int entityId) { }

	private PhysicsDebugKinematicObjectsControllerTickData FindKinematicObjectsControllerTickDataForEntityId(PhysicsDebugTickData data, int entityId) { }

	private PhysicsDebugTickData FindTickDataForTickIndex(long tickIndex, List<PhysicsDebugTickData> timeline) { }

	private void OverrideGameObjectMaterial(GameObject node, Material material) { }

	private void RemoveBattleCharacter(int entityId) { }

	private void RemoveBattleCharacters(HashSet<Int32> battleCharacters) { }

	private void RemoveCar(int entityId) { }

	private void RemoveCars(HashSet<Int32> cars) { }

	private void RemoveHelicopter(int entityId) { }

	private void RemoveHelicopters(HashSet<Int32> helicopters) { }

	private void RemoveKinematicObjectsController(int entityId) { }

	private void RemoveKinematicObjectsControllers(HashSet<Int32> kinematicObjects) { }

	private void SetBattleCharacterCharacterControllerInputVelocitySystemDataToView(ref PhysicsDebugCharacterControllerInputVelocitySystemView view, in PhysicsDebugCharacterControllerInputVelocitySystemTickData nextData) { }

	private void SetBattleCharacterDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data, PhysicsDebugBattleCharacterTickData nextData) { }

	private void SetBattleCharacterDebugDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data, PhysicsDebugBattleCharacterTickData nextData) { }

	private void SetBattleCharacterGroundAndWaterCheckBySphereCastDebugDataToView(ref PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastView view, in PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData nextData) { }

	private void SetBattleCharacterHeightAboveWaterDebugDataToView(ref PhysicsDebugBattleCharacterHeightAboveWaterView view, in PhysicsDebugBattleCharacterHeightAboveWaterTickData nextData) { }

	private void SetBattleCharacterManifoldsDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data, PhysicsDebugBattleCharacterTickData nextData) { }

	private void SetBattleCharacterTransformDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data) { }

	private void SetBattleCharacterVelocitiesDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data) { }

	private void SetBattleCharacterWaterCheckByCollisionsDebugDataToView(ref PhysicsDebugBattleCharacterWaterCheckByCollisionsView view, in PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData nextData) { }

	private void SetBattleCharacterWaterDebugDataToView(ref PhysicsDebugBattleCharacterWaterView view, in PhysicsDebugBattleCharacterWaterTickData nextData) { }

	private void SetCarDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data, PhysicsDebugCarTickData nextData) { }

	private void SetCarManifoldsDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data, PhysicsDebugCarTickData nextData) { }

	private void SetCarTransformDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data) { }

	private void SetCarVelocitiesDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data) { }

	private void SetCarWheelsDataToView(PhysicsDebugCarWheelView[] wheelsView, PhysicsDebugCarTickData data, PhysicsDebugCarWheelTickData[] wheelsNextData) { }

	private void SetCarWheelsGroundDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data, PhysicsDebugCarTickData nextData) { }

	private void SetCarWheelsTransformDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data) { }

	private void SetDeadReckoningDataToView(PhysicsDebugDeadReckoningView view, PhysicsDebugDeadReckoningData data) { }

	private void SetHelicopterDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data, PhysicsDebugHelicopterTickData nextData) { }

	private void SetHelicopterTransformDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data) { }

	private void SetHelicopterVelocitiesDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data) { }

	private void SetHelicopterWheelsDataToView(PhysicsDebugHelicopterWheelView[] wheelsView, PhysicsDebugHelicopterWheelTickData[] wheelsNextData) { }

	private void SetHelicopterWheelsGroundDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data, PhysicsDebugHelicopterTickData nextData) { }

	private void SetKinematicObjectsControllerDataToView(PhysicsDebugKinematicObjectsControllerView view, PhysicsDebugKinematicObjectsControllerTickData data, PhysicsDebugKinematicObjectsControllerTickData nextData) { }

	private void SetKinematicObjectsControllerTransformDataToView(PhysicsDebugKinematicObjectsControllerView view, PhysicsDebugKinematicObjectsControllerTickData data) { }

	private void SetTimeOffsetDataToView(PhysicsDebugTimeOffsetView view, PhysicsDebugTimeOffsetData data) { }

	private void ShowBattleCharacters(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData) { }

	private void ShowCars(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData) { }

	private void ShowHelicopters(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData) { }

	private void ShowKinematicObjectsControllers(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData) { }

	private void ShowRecord() { }

	public override void Update() { }

	private void UpdateReusedEntityIds(IEnumerable<Int32> ids) { }

}

