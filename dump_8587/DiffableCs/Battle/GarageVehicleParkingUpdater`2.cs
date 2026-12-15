//Type is in global namespace

public class GarageVehicleParkingUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public IDisposableContent<GarageVehicleParkingView> viewContent; //Field offset: 0x0
		public GarageVehicleSlotTargetView slotTargetView; //Field offset: 0x0
		public IDisposableContent<GarageVehicleSlotTargetView> slotTargetViewContent; //Field offset: 0x0

		public <>c__DisplayClass24_0() { }

		internal void <InitializeParking>b__0() { }

	}

	private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel; //Field offset: 0x0
	private bool _isShowParking; //Field offset: 0x0
	private bool _isVehicleSpawned; //Field offset: 0x0
	private bool _isActive; //Field offset: 0x0
	private IRegisterDisposable _registerDisposable; //Field offset: 0x0
	private CollectionTableDescription _collectionTableDescription; //Field offset: 0x0
	private readonly ICollectionTableDescriptionModel _collectionTableDescriptionModel; //Field offset: 0x0
	private readonly VehicleTypeDescription _vehicleTypeDescription; //Field offset: 0x0
	private readonly PlotModel _plotModel; //Field offset: 0x0
	private bool _isShowVehicle; //Field offset: 0x0
	private readonly MapMarkerType _markerType; //Field offset: 0x0
	private readonly InputActions _inputActions; //Field offset: 0x0
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x0
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x0
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x0
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x0
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x0
	private readonly BattleModel _battleModel; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x0
	private readonly Func<LocalizedString> _getVehicleName; //Field offset: 0x0
	private readonly float _visibleDistanceSqr; //Field offset: 0x0

	public GarageVehicleParkingUpdater`2(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection roomConnectionsBattle, InputActions inputActions, Func<LocalizedString> getVehicleName, MapMarkerType markerType, PlotModel plotModel, IRegisterDisposable plotEntityRegisterDisposable, VehicleTypeDescription vehicleTypeDescription) { }

	[CompilerGenerated]
	private void <.ctor>b__21_0() { }

	private void InitializeParking() { }

	private bool IsShowParking() { }

	public override void Update() { }

}

