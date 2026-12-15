namespace Game.Battle.SideMenu;

public class LeaveFromBattleDialogRules
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x18
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x20
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x30
	private readonly EndGameModel _endGameModel; //Field offset: 0x38
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x40
	private readonly BattleModel _battleModel; //Field offset: 0x48
	private bool _isRequesting; //Field offset: 0x50

	public LeaveFromBattleDialogRules(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, GlobalLocalizationKeys localizationKeys, NetworkStatusModel networkStatusModel, IRoomConnection battleRoomConnection, BattleModel battleModel) { }

	private Text GetLeaveGameDescription() { }

	public void OpenLeaveGameDialog() { }

	private void QuitGame() { }

	private void ToMainMenu() { }

	private bool Validator() { }

}

