namespace Game.Global.TooltipMini;

public class OpenTooltipMiniOnTriggerUpdater : UpdaterPoolItem, IUpdater
{
	private InputModel _inputModel; //Field offset: 0x20
	private TooltipMiniModel _tooltipModel; //Field offset: 0x28
	private RectTransform _hoveringTransform; //Field offset: 0x30
	private TooltipMiniContext _context; //Field offset: 0x38
	private TooltipPositionSettings _tooltipPositionSettings; //Field offset: 0x40
	private bool _isOpenedByUs; //Field offset: 0x70

	public OpenTooltipMiniOnTriggerUpdater() { }

	private void CloseOwnTooltip() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public OpenTooltipMiniOnTriggerUpdater Init(InputModel inputModel, TooltipMiniModel tooltipModel, RectTransform hoveringTransform, TooltipMiniContext context, TooltipPositionSettings tooltipPositionSettings) { }

	protected virtual void OnUpdate() { }

}

