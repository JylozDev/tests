namespace Game.Battle.UiUpdater;

public class HideMainPanelByScreenUpdater : IUpdater
{
	private enum ScreenStatesGroup : int
	{
		none = -1,
		closed = 0,
		inventory_opened = 1,
		side_menu_opened = 2,
	}

	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x10
	private readonly AimPointerView _aimPointerView; //Field offset: 0x18
	private readonly AimSightsUiView _aimSightsUiView; //Field offset: 0x20
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x28
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x30
	private readonly PopUpPresentationDialogModel _popUpPresentationDialogModel; //Field offset: 0x38
	private readonly IBattleUiView _battleUiView; //Field offset: 0x40
	private readonly ITopBattleUIView _topBattleUIView; //Field offset: 0x48
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x50
	private readonly RouletteDialogModel _rouletteDialogModel; //Field offset: 0x58
	private readonly CodexDialogModel _codexDialogModel; //Field offset: 0x60
	private readonly CopEquipDialogModel _copEquipDialogModel; //Field offset: 0x68
	private readonly VendorTreeDialogModel _vendorTreeDialogModel; //Field offset: 0x70
	private readonly LaptopDialogModel _laptopDialogModel; //Field offset: 0x78
	private readonly LandOwnershipDialogModel _landOwnershipDialogModel; //Field offset: 0x80
	private readonly AchievementsDialogModel _achievementsDialogModel; //Field offset: 0x88
	private readonly ScreenModel _sideMenuDialogScreenModel; //Field offset: 0x90
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x98
	private readonly TattooUnlockDialogModel _tattooUnlockDialogModel; //Field offset: 0xA0
	private ScreenStatesGroup _oldState; //Field offset: 0xA8
	private bool _isFullScreen; //Field offset: 0xAC

	public HideMainPanelByScreenUpdater(AimPointerView aimPointerView, AimSightsUiView aimSightsUiView, IBattleUiView battleUiView, ITopBattleUIView topBattleUIView, BattleModel battleModel, GlobalModel globalModel, BattleScreenView battleScreenView, SideMenuDialogScreenModel sideMenuScreenScreenModel) { }

	private ScreenStatesGroup GetNewState() { }

	private bool IsOpened(ScreenModel screenModel) { }

	public override void Update() { }

}

