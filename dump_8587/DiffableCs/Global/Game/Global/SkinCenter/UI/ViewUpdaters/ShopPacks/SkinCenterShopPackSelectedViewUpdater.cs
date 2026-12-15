namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterShopPackSelectedViewUpdater : IUpdater
{
	private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel; //Field offset: 0x10
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x28
	private ShopPackDescription _selectedPack; //Field offset: 0x30
	private SkinCenterShopPacksViewDescription _viewDescription; //Field offset: 0x38
	private long _selectedPackEndTs; //Field offset: 0x40
	private bool _isBackgroundLoaded; //Field offset: 0x48
	private bool _isPacksLoaded; //Field offset: 0x49

	public SkinCenterShopPackSelectedViewUpdater(SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private void SetLoadedState() { }

	private void SetLoadState() { }

	private void SetPacksLoaded(bool isLoaded) { }

	private void SetPreviewBackground() { }

	private void ShowTimerOrHide(bool show, long endTs) { }

	public override void Update() { }

	private void UpdateLoadState() { }

}

