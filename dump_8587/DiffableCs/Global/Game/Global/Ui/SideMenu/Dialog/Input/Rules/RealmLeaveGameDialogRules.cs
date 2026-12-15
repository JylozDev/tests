namespace Game.Global.UI.SideMenu.Dialog.Input.Rules;

public class RealmLeaveGameDialogRules
{
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x10
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x18
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x20
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x28
	private readonly EndGameModel _endGameModel; //Field offset: 0x30

	public RealmLeaveGameDialogRules(GlobalScreenContent globalScreenContent, GlobalModel globalModel, NetworkStatusModel networkStatusModel) { }

	public void OpenLeaveGameDialog() { }

	private void QuitGame() { }

	private void ToMainMenu() { }

	private bool Validator() { }

}

