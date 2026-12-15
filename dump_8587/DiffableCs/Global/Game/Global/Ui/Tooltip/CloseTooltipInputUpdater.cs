namespace Game.Global.UI.Tooltip;

public class CloseTooltipInputUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _tooltipView; //Field offset: 0x28
	private InputActions _inputActions; //Field offset: 0x30

	public CloseTooltipInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CloseTooltipInputUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, InputActions inputActions) { }

	protected virtual void OnUpdate() { }

}

