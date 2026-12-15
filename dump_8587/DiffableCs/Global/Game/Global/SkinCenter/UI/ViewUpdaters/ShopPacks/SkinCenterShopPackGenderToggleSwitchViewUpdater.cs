namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterShopPackGenderToggleSwitchViewUpdater : IUpdater
{
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x10
	private readonly SkinCenterGenderToggleSwitchView _view; //Field offset: 0x18
	private bool _isActive; //Field offset: 0x20

	public SkinCenterShopPackGenderToggleSwitchViewUpdater(SkinCenterShopPackPreviewModel previewModel, SkinCenterGenderToggleSwitchView view) { }

	private int GetState() { }

	private void SetStateNoAnim() { }

	public override void Update() { }

}

