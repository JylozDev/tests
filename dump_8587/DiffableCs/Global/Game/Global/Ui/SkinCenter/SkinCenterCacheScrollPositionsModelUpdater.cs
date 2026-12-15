namespace Game.Global.UI.SkinCenter;

public class SkinCenterCacheScrollPositionsModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly ScrollRect _scrollViewWithStickyHeaders; //Field offset: 0x18
	private readonly ScrollRect _slicedScrollView; //Field offset: 0x20
	private SkinCenterTab _lastTab; //Field offset: 0x28

	public SkinCenterCacheScrollPositionsModelUpdater(SkinCenterDialogModel dialogModel, ScrollRect scrollViewWithStickyHeaders, ScrollRect slicedScrollView) { }

	public override void Update() { }

}

