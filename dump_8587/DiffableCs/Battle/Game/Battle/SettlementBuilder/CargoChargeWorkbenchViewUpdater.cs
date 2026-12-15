namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchViewUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public CargoChargeWorkbenchSpeedupUpgradeSlotDescription slot; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <Init>b__0(CargoChargeWorkbenchSpeedupUpgradeSlotDescription t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public CargoChargeWorkbenchSpeedupUpgradeModel upgradeModel; //Field offset: 0x10

		public <>c__DisplayClass1_1() { }

		internal bool <Init>b__1() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public CargoChargeWorkbenchViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoChargeWorkbenchViewUpdater Init(CargoChargeWorkbenchModel model, BattleModel battleModel, GlobalModel globalModel, CargoChargeWorkbenchView view, CargoChargeWorkbenchViewDescription viewDescription, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

