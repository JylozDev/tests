namespace Game.Battle.Entities.Plot;

public class MoneyWorkbenchViewUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> speedupSlot; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <Init>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public MoneyWorkbenchViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateCashLootNode(MoneyWorkbenchView moneyWorkbenchView, IMoneyWorkbenchModel moneyWorkbench, IRoomConnection roomConnection, ITargetSubsystem targetSubsystem, BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable, BattleScreenContent battleScreenContent, PlotEntityModel plotEntityModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	protected virtual void Dispose() { }

	public MoneyWorkbenchViewUpdater Init(IMoneyWorkbenchModel moneyWorkbench, MoneyWorkbenchView moneyWorkbenchView, ITargetSubsystem targetSubsystem, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, PlotEntityModel plotEntityModel, IRoomConnection battleConnection, IPartyMemberAccessModel partyMemberAccessModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

