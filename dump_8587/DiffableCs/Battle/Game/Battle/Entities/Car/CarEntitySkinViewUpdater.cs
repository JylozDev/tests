namespace Game.Battle.Entities.Car;

public class CarEntitySkinViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public CarEntitySkinViewUpdater <>4__this; //Field offset: 0x10
		public IDisposableContent<CarEntityView> carViewContent; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <CreateCar>b__0() { }

	}

	private readonly CarEntityModel _entityModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private readonly Dictionary<Int32, CarEntityView> _carEntityViews; //Field offset: 0x48
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleCollidersViews; //Field offset: 0x50
	private readonly CarViewDescription _carViewDescription; //Field offset: 0x58
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x60
	private readonly ScopesLoadingModel _vehiclesLoadingModel; //Field offset: 0x68
	private IUpdater _viewUpdater; //Field offset: 0x70

	public CarEntitySkinViewUpdater(CarEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, Dictionary<Int32, CarEntityView> carEntityViews, Dictionary<Int32, VehicleEntityView> vehicleCollidersViews, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__13_0() { }

	private void CreateCar() { }

	public override void Update() { }

}

