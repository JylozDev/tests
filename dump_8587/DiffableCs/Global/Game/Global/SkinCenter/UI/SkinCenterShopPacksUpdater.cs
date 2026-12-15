namespace Game.Global.SkinCenter.UI;

public class SkinCenterShopPacksUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x18
	private readonly IUpdater _viewUpdater; //Field offset: 0x20
	private readonly IUpdater _cosmeticTooltipUpdater; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30
	private SkinCenterTab _lastTab; //Field offset: 0x38

	public SkinCenterShopPacksUpdater(SkinCenterDialogModel dialogModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, GlobalModel globalModel, IComponentInstantiateContent<SkinCenterShopPackView> packContent, IComponentInstantiateContent<SkinCenterSetPackView> setPackContent, IComponentInstantiateContent<SkinCenterPackPreviewItemView> packPreviewItemContent, GlobalScreenContent globalScreenContent, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void ResetGenderToggleSwitch() { }

	private void ResetPackPreviewOnOpen(SkinCenterTab currentTab) { }

	public override void Update() { }

}

