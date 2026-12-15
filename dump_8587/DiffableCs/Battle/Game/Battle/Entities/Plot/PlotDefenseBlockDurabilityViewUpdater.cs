namespace Game.Battle.Entities.Plot;

public class PlotDefenseBlockDurabilityViewUpdater : UpdaterPoolItem, IUpdater
{
	private PlotDefenseBlockDurabilityView _view; //Field offset: 0x20
	private DefenseBlockPrivateModel _block; //Field offset: 0x28
	private IUpdater _updater; //Field offset: 0x30

	public PlotDefenseBlockDurabilityViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotDefenseBlockDurabilityViewUpdater Init(TooltipMiniModel tooltipMiniModel, InputModel tooltipInputModel, PlotDefenseBlockDurabilityView view, DefenseBlockPrivateModel block, RaidLocalization raidLocalization, SettlementBonusModel settlementBonusModel, PlayerEntityModel playerEntityModel, PlotModel plotModel, DefenseBlockPrivateModel defenseBlockModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private void UpdateDurabilityView() { }

}

