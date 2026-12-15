namespace Game.Global.Inventory;

public class TooltipIntentionUpdater : UpdaterPoolItem, IUpdater
{
	protected TooltipModel _tooltipModel; //Field offset: 0x20

	public TooltipIntentionUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipIntentionUpdater Init(TooltipModel tooltipModel) { }

	protected virtual void OnUpdate() { }

}

