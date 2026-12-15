namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterShopPackViewUpdater : IUpdater
{
	private readonly SkinCenterShopPacksModel _model; //Field offset: 0x10
	private readonly ShopPackDescription _description; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly ILoadedContent<Sprite> _background; //Field offset: 0x30
	private readonly LocalizedString _header; //Field offset: 0x38
	private readonly State _state; //Field offset: 0x40
	private readonly SkinCenterShopPackView _view; //Field offset: 0x48
	private readonly long _endTs; //Field offset: 0x50
	private IDisposableContent<SkinCenterShopPackView> _content; //Field offset: 0x58
	private bool _isBackgroundLoaded; //Field offset: 0x60

	public SkinCenterShopPackViewUpdater(SkinCenterShopPacksModel model, ShopPackDescription description, SkinCenterShopPacksViewDescriptions viewDescriptions, ShopPackOwnershipModel shopPackOwnership, Transform container, INow now, IComponentInstantiateContent<SkinCenterShopPackView> packContentTemplate, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private static long GetCardEndTs(SkinCenterShopPacksModel model, ShopPackDescription description) { }

	private void SetLoadedState() { }

	private void SetLoadState() { }

	public override void Update() { }

	private void UpdateLoadState() { }

}

