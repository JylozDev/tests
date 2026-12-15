namespace Game.Battle.VendorTree;

public class VendorTreeUnselectUpdater : IUpdater
{
	private readonly VendorTreeDialogModel _model; //Field offset: 0x10
	private readonly ScrollRect _scrollView; //Field offset: 0x18
	private float _normalizedZoom; //Field offset: 0x20

	public VendorTreeUnselectUpdater(VendorTreeDialogModel model, ScrollRect scrollView) { }

	public override void Update() { }

}

