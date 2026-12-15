namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench.Slot;

internal class CargoProductionWorkbenchSlotUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public Marker3DCargoWorkbenchModel workbenchMarkerModel; //Field offset: 0x10
		public CargoProductionWorkbenchSlotUpdater <>4__this; //Field offset: 0x18
		public IDisposableContent<CargoView> content; //Field offset: 0x20

		public <>c__DisplayClass15_0() { }

		internal void <CreateCargoProduction>b__0() { }

	}

	private readonly CargoProductionWorkbenchResultCargoSlotModel _slot; //Field offset: 0x10
	private readonly BattleScreenContent _content; //Field offset: 0x18
	private readonly BattleModel _battle; //Field offset: 0x20
	private readonly CargoSlotView _cargoSlotView; //Field offset: 0x28
	private readonly GlobalModel _global; //Field offset: 0x30
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x38
	private readonly CargoProductionWorkbenchModel _cargoProductionWorkbenchModel; //Field offset: 0x40
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x48
	private IUpdater _updater; //Field offset: 0x50
	private IRegisterDisposable _registerDisposable; //Field offset: 0x58
	private CargoDescription _cargo; //Field offset: 0x60
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x68
	private bool _isInitialized; //Field offset: 0x70

	public CargoProductionWorkbenchSlotUpdater(CargoProductionWorkbenchResultCargoSlotModel slot, GlobalModel global, BattleModel battle, CargoSlotView cargoSlotView, BattleScreenContent content, ITargetSubsystem targetSubsystem, CargoProductionWorkbenchModel cargoProductionWorkbenchModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__13_0() { }

	private void CreateCargoProduction() { }

	public override void Update() { }

}

