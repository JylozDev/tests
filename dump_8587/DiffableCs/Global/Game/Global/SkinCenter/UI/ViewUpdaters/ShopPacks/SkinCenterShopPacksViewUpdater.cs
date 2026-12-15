namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterShopPacksViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x18
	private readonly List<IUpdater> _shopPacksUpdaters; //Field offset: 0x20
	private readonly List<IUpdater> _packPreviewUpdaters; //Field offset: 0x28

	public SkinCenterShopPacksViewUpdater(SkinCenterDialogModel dialogModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, GlobalUISoundModel uiSoundModel, INow now, IComponentInstantiateContent<SkinCenterShopPackView> packContent, IComponentInstantiateContent<SkinCenterSetPackView> setPackContent, IComponentInstantiateContent<SkinCenterPackPreviewItemView> packPreviewItemContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

