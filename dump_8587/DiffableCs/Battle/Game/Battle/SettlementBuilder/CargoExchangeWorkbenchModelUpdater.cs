namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchModelUpdater : IUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> _cargoExchangeWorkbenchesData; //Field offset: 0x20
	private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _cargoExchangeWorkbenchesModel; //Field offset: 0x28
	private readonly OutbuildingSlotDescription _outbuildingSlotDescription; //Field offset: 0x30
	private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription; //Field offset: 0x38
	private readonly OrientedPoint _cargoWorkbenchPoint; //Field offset: 0x40
	private readonly CargoExchangeWorkbenchEntityIds _cargoExchangeWorkbenchEntityIds; //Field offset: 0x48
	private CargoExchangeWorkbenchDescription _description; //Field offset: 0x50
	private CargoExchangeWorkbenchData _workbenchData; //Field offset: 0x58

	public CargoExchangeWorkbenchModelUpdater(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> cargoExchangeWorkbenchesData, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, OutbuildingSlotDescription outbuildingSlotDescription, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, OrientedPoint cargoWorkbenchPoint, CargoExchangeWorkbenchEntityIds cargoExchangeWorkbenchEntityIds, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	private void Create(CargoExchangeWorkbenchDescription description, CargoExchangeWorkbenchData workbenchData) { }

	private void Destroy() { }

	private CargoExchangeWorkbenchDescription GetCargoExchangeWorkbenchDescription() { }

	public override void Update() { }

}

