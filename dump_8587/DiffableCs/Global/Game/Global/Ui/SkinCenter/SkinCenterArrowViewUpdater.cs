namespace Game.Global.UI.SkinCenter;

public class SkinCenterArrowViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x18
	private readonly SkinCenterDialogView _view; //Field offset: 0x20

	public SkinCenterArrowViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterDialogView view) { }

	public override void Update() { }

}

