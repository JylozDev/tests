namespace Game.Global.UI.Tooltip;

public class TooltipVisiblePositionUpdater : UpdaterPoolItem, IUpdater
{
	private ItemTooltipView _tooltipView; //Field offset: 0x20
	private TooltipModel _tooltipModel; //Field offset: 0x28
	private bool _isOpen; //Field offset: 0x30
	private Vector2 _oldPosition; //Field offset: 0x34
	private Vector2 _oldSize; //Field offset: 0x3C
	private bool _isDescriptionOpen; //Field offset: 0x44
	private bool _isActionOpen; //Field offset: 0x45

	public TooltipVisiblePositionUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipVisiblePositionUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView) { }

	protected virtual void OnUpdate() { }

	private void UpdatePosition() { }

}

