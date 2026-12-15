namespace Game.MainMenu;

public class MainMenuDialogInputUpdater : IInputHandler
{
	private readonly MainMenuModalDialogFactory _dialogFactory; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x20
	private readonly IInitedModel _regionUserInitedModel; //Field offset: 0x28
	private readonly CommunityReferenceDescription _communityReferenceDescription; //Field offset: 0x30
	private readonly FutureUpdatesDialogModel _futureUpdatesDialogModel; //Field offset: 0x38
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x40
	private readonly CarouselModel<MainMenuShopPackCarouselItem> _shopPacksCarouselModel; //Field offset: 0x48
	private bool _needShowEarlyAccess; //Field offset: 0x50
	private bool _inProgress; //Field offset: 0x51
	private ModalDialogData _editNicknameDataModel; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x60

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public MainMenuDialogInputUpdater(MainMenuModalDialogFactory dialogFactory, MainMenuDialogView mainMenuDialogView, GlobalModel globalModel, MainMenuModel mainMenuModel, bool hasAnnouncements, bool isShopPacksWidgetShown, CarouselModel<MainMenuShopPackCarouselItem> shopPacksCarouselModel, NetworkStatusModel networkStatusModel, IInitedModel regionUserInitedModel, GlobalScreenContent globalScreenContent) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnBattlePassWidgetClicked() { }

	private void OnDiscordCommunityClicked() { }

	private void OnEditNicknameClicked() { }

	private void OnFutureUpdatesClicked() { }

	private void OnPlayButtonClicked() { }

	private void OnReputationClicked() { }

	private void OnSettingsClicked() { }

	private void OnShopPacksWidgetClicked() { }

	private void OnSkinCenterClicked() { }

	private void OnTelegramCommunityClicked() { }

}

