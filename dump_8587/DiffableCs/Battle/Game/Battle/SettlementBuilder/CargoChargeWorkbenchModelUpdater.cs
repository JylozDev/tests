namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchModelUpdater : UpdaterPoolItem, IUpdater
{
	private PlotSlotDescription _plotSlotDescription; //Field offset: 0x20
	private OutbuildingSlotDescription _outbuildingSlotDescription; //Field offset: 0x28
	private PlotBuildingCargoChargeWorkbenchSlotDescription _slot; //Field offset: 0x30
	private DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> _data; //Field offset: 0x38
	private CargoChargeWorkbenchesModel _model; //Field offset: 0x40
	private CargoChargeWorkbenchEntityIds _entityIds; //Field offset: 0x48
	private OrientedPoint _orientedPoint; //Field offset: 0x50
	private PhysicsSceneModel _physicsSceneModel; //Field offset: 0x58
	private WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x60
	private CargoChargeWorkbenchDescription _description; //Field offset: 0x68
	private CargoChargeWorkbenchData _workbenchData; //Field offset: 0x70

	public CargoChargeWorkbenchModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void Create(CargoChargeWorkbenchDescription description, CargoChargeWorkbenchData workbenchData) { }

	private void Destroy() { }

	protected virtual void Dispose() { }

	private CargoChargeWorkbenchDescription GetDescription() { }

	public CargoChargeWorkbenchModelUpdater Init(PlotSlotDescription plotSlotDescription, OutbuildingSlotDescription outbuildingSlotDescription, PlotBuildingCargoChargeWorkbenchSlotDescription slot, DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> data, CargoChargeWorkbenchesModel model, CargoChargeWorkbenchEntityIds entityIds, OrientedPoint orientedPoint, PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel) { }

	protected virtual void OnUpdate() { }

}

