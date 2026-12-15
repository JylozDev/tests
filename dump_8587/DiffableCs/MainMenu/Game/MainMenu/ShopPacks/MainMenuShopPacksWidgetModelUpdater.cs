namespace Game.MainMenu.ShopPacks;

public class MainMenuShopPacksWidgetModelUpdater : IUpdater
{
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x10
	private readonly CarouselModel<MainMenuShopPackCarouselItem> _carouselModel; //Field offset: 0x18
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly ShopPackOwnershipModel _shopPackOwnership; //Field offset: 0x28
	private readonly List<ShopPackDescription> _storefrontPacks; //Field offset: 0x30
	private readonly List<ShopPackDescription> _packs; //Field offset: 0x38
	private readonly Dictionary<ShopPackDescription, MainMenuShopPackCarouselItem> _reusedItems; //Field offset: 0x40
	private bool _isLoading; //Field offset: 0x48
	private int _loadVersion; //Field offset: 0x4C

	public MainMenuShopPacksWidgetModelUpdater(SkinCenterShopPacksModel shopPacksModel, ShopPackOwnershipModel shopPackOwnership, CarouselModel<MainMenuShopPackCarouselItem> carouselModel, SkinCenterShopPacksViewDescriptions viewDescriptions) { }

	private void AddNewItems() { }

	private void AddStorefrontPacks(bool isPurchased) { }

	private void CollectAvailablePacks() { }

	private void CollectStorefrontPacks() { }

	private MainMenuShopPackCarouselItem FindReusedItem(ShopPackDescription pack) { }

	private bool HasItem(ShopPackDescription pack) { }

	private bool IsInPacksOrder() { }

	private void RebuildInPacksOrder() { }

	private void RemoveGoneItems() { }

	public override void Update() { }

}

