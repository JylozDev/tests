namespace Game.Global.TooltipMini;

public class TooltipMiniViewUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public TooltipMiniViewUpdater(SlotTooltipMiniView tooltipView, GlobalUISoundModel uiSoundModel, TooltipMiniModel tooltipModel, IRegisterDisposable disposable) { }

	public override void Update() { }

}

