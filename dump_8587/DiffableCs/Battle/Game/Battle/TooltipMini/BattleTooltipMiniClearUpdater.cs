namespace Game.Battle.TooltipMini;

public class BattleTooltipMiniClearUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipMiniModel _tooltipModel; //Field offset: 0x20

	public BattleTooltipMiniClearUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleTooltipMiniClearUpdater Init(TooltipMiniModel tooltipModel) { }

	protected virtual void OnUpdate() { }

}

