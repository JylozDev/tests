namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterShopPacksPresentationViewUpdater : IUpdater
{
	private readonly ShopPackOwnershipModel _shopPackOwnership; //Field offset: 0x10
	private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel; //Field offset: 0x18
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x30
	private readonly IComponentInstantiateContent<SkinCenterShopPackView> _packContent; //Field offset: 0x38
	private readonly IComponentInstantiateContent<SkinCenterSetPackView> _setPackContent; //Field offset: 0x40
	private readonly GlobalModel _globalModel; //Field offset: 0x48
	private readonly UpdaterPool _updaterPool; //Field offset: 0x50
	private readonly List<IUpdater> _updaters; //Field offset: 0x58
	private bool _presented; //Field offset: 0x60
	private int _presentedLoadVersion; //Field offset: 0x64
	private IRegisterDisposable _disposable; //Field offset: 0x68

	public SkinCenterShopPacksPresentationViewUpdater(ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, INow now, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<SkinCenterShopPackView> packContent, IComponentInstantiateContent<SkinCenterSetPackView> setPackContent, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void CreatePresentation() { }

	private void DisposePresentation() { }

	public override void Update() { }

}

