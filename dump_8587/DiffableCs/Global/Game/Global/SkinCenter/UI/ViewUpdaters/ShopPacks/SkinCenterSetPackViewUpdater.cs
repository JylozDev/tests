namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterSetPackViewUpdater : IUpdater
{
	private readonly SetPackModel _setPackModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x20
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly SkinCenterSetPackView _view; //Field offset: 0x30
	private readonly List<IUpdater> _updaters; //Field offset: 0x38
	private readonly InputModel _tooltipInputModel; //Field offset: 0x40
	private IDisposableContent<SkinCenterSetPackView> _content; //Field offset: 0x48

	public SkinCenterSetPackViewUpdater(SkinCenterShopPacksModel model, in SetPackModel setPackModel, SkinCenterShopPacksViewDescriptions viewDescriptions, SkinCenterShopPacksView view, INow now, ShopPackOwnershipModel shopPackOwnership, IComponentInstantiateContent<SkinCenterShopPackView> packContentTemplate, IComponentInstantiateContent<SkinCenterSetPackView> setPackContentTemplate, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void AddTooltipUpdaters(GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

