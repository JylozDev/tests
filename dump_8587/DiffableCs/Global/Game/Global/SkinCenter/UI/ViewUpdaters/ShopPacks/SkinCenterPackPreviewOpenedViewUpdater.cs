namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterPackPreviewOpenedViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x18
	private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel; //Field offset: 0x20
	private readonly ShopPackOwnershipModel _shopPackOwnership; //Field offset: 0x28
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x40
	private readonly Text<Money> _buyButtonText; //Field offset: 0x48
	private ShopPackDescription _openedPack; //Field offset: 0x50
	private long _openedPackEndTs; //Field offset: 0x58
	private int _purchasedLoadVersion; //Field offset: 0x60
	private bool _isOpenedPackPurchased; //Field offset: 0x64
	private Nullable<Boolean> _isBuyButtonVisible; //Field offset: 0x65
	private Nullable<Boolean> _isTimerOver; //Field offset: 0x67

	public SkinCenterPackPreviewOpenedViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterShopPacksModel skinCenterShopPacksModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksView view, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	private void ClearOpenedPack() { }

	private void RefreshOfferIfStillListed() { }

	private void SetOpenedPack(ShopPackDescription description) { }

	private void ShowTimerOrHide(bool show, long endTs, long now) { }

	public override void Update() { }

	private void UpdateBuyButton() { }

	private void UpdatePurchasedState() { }

}

