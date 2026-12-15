namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchModelUpdater : IUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> _workbenchesData; //Field offset: 0x20
	private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> _cargoOpenWorkbenchesModel; //Field offset: 0x28
	private readonly OutbuildingSlotDescription _outbuildingSlotDescription; //Field offset: 0x30
	private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription; //Field offset: 0x38
	private readonly OrientedPoint _cargoWorkbenchPoint; //Field offset: 0x40
	private readonly CargoOpenWorkbenchEntityIds _cargoOpenWorkbenchEntityIds; //Field offset: 0x48
	private CargoOpenWorkbenchDescription _description; //Field offset: 0x50
	private CargoOpenWorkbenchData _workbenchData; //Field offset: 0x58

	public CargoOpenWorkbenchModelUpdater(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> workbenchesData, CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, OutbuildingSlotDescription outbuildingSlotDescription, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, OrientedPoint cargoWorkbenchPoint, CargoOpenWorkbenchEntityIds cargoOpenWorkbenchEntityIds, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	private void Create(CargoOpenWorkbenchDescription description, CargoOpenWorkbenchData workbenchData) { }

	private void Destroy() { }

	private CargoOpenWorkbenchDescription GetCargoWorkbenchDescription() { }

	public override void Update() { }

}

