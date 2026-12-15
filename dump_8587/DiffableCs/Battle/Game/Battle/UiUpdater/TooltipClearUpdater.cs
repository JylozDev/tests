namespace Game.Battle.UiUpdater;

public class TooltipClearUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20

	public TooltipClearUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipClearUpdater Init(TooltipModel tooltipModel) { }

	protected virtual void OnUpdate() { }

}

