namespace Game.Battle.EntityModel.Player.Debug;

public class DebugEntityIdUpdater : IUpdater
{
	private readonly LocationDescription _location; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly DebugEntityIdView _view; //Field offset: 0x28
	private readonly Camera _camera; //Field offset: 0x30
	private readonly DebugEntityLabelBoard _board; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"name", "contains"})]
	private readonly ValueTuple<String, Func`2<Int32, Boolean>>[] _interactTypeNames; //Field offset: 0x40
	private bool _canUpdate; //Field offset: 0x48

	public DebugEntityIdUpdater(LocationDescription location, IBattleEntitiesModel battleEntitiesModel, WorldEntitiesModel worldEntitiesModel, BattleScreenView battleScreenView) { }

	private void AccessEntities() { }

	private DebugEntityLabel Begin(DebugEntityLabelCategory category, string title, Vector3 position) { }

	private void CargoOpenWorkbench(CargoOpenWorkbenchModel cargoOpenWorkbenchModel) { }

	private void CargoOpenWorkbenches() { }

	private bool CheckDistanceToCharacter(Vector3 targetPosition) { }

	private void DrawEntities() { }

	private void DrawLabels() { }

	private void DrawPlotVehicleGarage(string title, DescriptionModel<LocationGarageDescription`1<T>> descriptionModel) { }

	private void FurnitureLoots() { }

	private void InteractEntities() { }

	private void MoneyWorkbench(IMoneyWorkbenchModel moneyWorkbenchModel) { }

	private void MoneyWorkbenches() { }

	private void OnDrawGizmos() { }

	private void PlotContainers() { }

	private void PlotVehicleGarages() { }

	private void PlotVehicles() { }

	private string ResolveInteractTypeName(int entityId) { }

	private void Storages() { }

	public override void Update() { }

	private void Vehicles() { }

	private void VehicleSpawners() { }

}

