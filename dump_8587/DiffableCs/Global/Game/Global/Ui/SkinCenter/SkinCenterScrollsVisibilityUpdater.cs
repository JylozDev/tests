namespace Game.Global.UI.SkinCenter;

public class SkinCenterScrollsVisibilityUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SliceScrollView _simpleScrollView; //Field offset: 0x18
	private readonly SkinCenterContainerView _scrollWithStickyHeadersView; //Field offset: 0x20

	public SkinCenterScrollsVisibilityUpdater(SkinCenterDialogModel dialogModel, SliceScrollView simpleScrollView, SkinCenterContainerView scrollWithStickyHeadersView) { }

	public override void Update() { }

}

