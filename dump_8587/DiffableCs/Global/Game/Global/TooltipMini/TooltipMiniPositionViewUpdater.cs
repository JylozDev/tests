namespace Game.Global.TooltipMini;

public class TooltipMiniPositionViewUpdater : IUpdater
{
	private readonly SlotTooltipMiniView _tooltipView; //Field offset: 0x10
	private readonly TooltipMiniModel _tooltipModel; //Field offset: 0x18
	private Vector2 _oldPosition; //Field offset: 0x20
	private Vector2 _oldSize; //Field offset: 0x28
	private bool _isOpen; //Field offset: 0x30

	public TooltipMiniPositionViewUpdater(SlotTooltipMiniView tooltipView, TooltipMiniModel tooltipModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

	private void UpdatePosition() { }

}

