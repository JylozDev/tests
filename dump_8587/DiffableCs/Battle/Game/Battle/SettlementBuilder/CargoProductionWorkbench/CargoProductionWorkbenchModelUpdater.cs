namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchModelUpdater : IUpdater
{
	private readonly PlotSlotDescription _plotSlot; //Field offset: 0x10
	private readonly OutbuildingSlotDescription _outbuildingSlot; //Field offset: 0x18
	private readonly CargoProductionWorkbenchSlotDescription _slot; //Field offset: 0x20
	private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> _data; //Field offset: 0x28
	private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _model; //Field offset: 0x30
	private readonly CargoProductionWorkbenchEntityIds _entityIds; //Field offset: 0x38
	private readonly OrientedPoint _orientedPoint; //Field offset: 0x40
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x48
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x50
	private CargoProductionWorkbenchDescription _description; //Field offset: 0x58
	private CargoProductionWorkbenchData _workbenchData; //Field offset: 0x60

	public CargoProductionWorkbenchModelUpdater(PlotSlotDescription plotSlot, OutbuildingSlotDescription outbuildingSlot, CargoProductionWorkbenchSlotDescription slot, DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> data, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> model, CargoProductionWorkbenchEntityIds entityIds, OrientedPoint orientedPoint, PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	private void Create(CargoProductionWorkbenchDescription description, CargoProductionWorkbenchData workbenchData) { }

	private void Destroy() { }

	private CargoProductionWorkbenchDescription GetDescription() { }

	public override void Update() { }

}

