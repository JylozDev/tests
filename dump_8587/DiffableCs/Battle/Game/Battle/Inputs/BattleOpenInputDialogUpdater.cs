namespace Game.Battle.Inputs;

public class BattleOpenInputDialogUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly InputModel _backInputModel; //Field offset: 0x38
	private readonly InputModel _useInputModel; //Field offset: 0x40
	private readonly InputModel _openInventoryInput; //Field offset: 0x48
	private readonly InputModel _openMapInput; //Field offset: 0x50
	private readonly SideMenuDialogScreenModel _sideMenuDialog; //Field offset: 0x58
	private readonly InputModel _openSideMenuDialogInput; //Field offset: 0x60
	private readonly InputModel _openEmotionDialogInput; //Field offset: 0x68
	private readonly InputModel _openClanBattleDialogInput; //Field offset: 0x70
	private readonly InputModel _openClanShowdownInputModel; //Field offset: 0x78
	private readonly EmotionDialogModel _emotionDialog; //Field offset: 0x80
	private readonly ScreenModel _clanBattleDialog; //Field offset: 0x88
	private readonly ClanDialogModel _clanDialogModel; //Field offset: 0x90
	private readonly LeaveFromBattleDialogRules _leaveFromBattleDialogRules; //Field offset: 0x98
	private readonly VendorTreeDialogModel _vendorTreeDialogModel; //Field offset: 0xA0
	private readonly LandOwnershipDialogModel _landOwnershipDialogModel; //Field offset: 0xA8
	private bool _isRequesting; //Field offset: 0xB0

	public BattleOpenInputDialogUpdater(BattleModel battleModel, GlobalModel globalModel, NetworkStatusModel networkStatusModel, IRoomConnection roomConnection, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent) { }

	private bool IsAnyClanShowdownActive() { }

	public override void Update() { }

}

