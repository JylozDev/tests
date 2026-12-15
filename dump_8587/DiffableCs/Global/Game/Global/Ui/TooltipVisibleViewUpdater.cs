namespace Game.Global.Ui;

public class TooltipVisibleViewUpdater : UpdaterPoolItem, IUpdater
{
	private ItemTooltipView _tooltipView; //Field offset: 0x20
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private TooltipModel _tooltipModel; //Field offset: 0x30
	private bool _isOpen; //Field offset: 0x38
	private bool _isDescriptionOpen; //Field offset: 0x39
	private bool _isActionOpen; //Field offset: 0x3A

	public TooltipVisibleViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipVisibleViewUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, GlobalUISoundModel uiSoundModel) { }

	protected virtual void OnUpdate() { }

}

