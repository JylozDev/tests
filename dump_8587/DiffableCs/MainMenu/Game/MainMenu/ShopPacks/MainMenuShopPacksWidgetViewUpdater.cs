namespace Game.MainMenu.ShopPacks;

public class MainMenuShopPacksWidgetViewUpdater : IUpdater
{
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x10
	private readonly CarouselModel<MainMenuShopPackCarouselItem> _carouselModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly MainMenuShopPacksWidgetView _view; //Field offset: 0x28
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x30

	public MainMenuShopPacksWidgetViewUpdater(SkinCenterShopPacksModel shopPacksModel, CarouselModel<MainMenuShopPackCarouselItem> carouselModel, INow now, MainMenuShopPacksWidgetView view, SkinCenterShopPacksViewDescriptions viewDescriptions) { }

	public override void Update() { }

}

