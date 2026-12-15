namespace Game.MainMenu;

public class HideMainMenuDialogUpdater : IUpdater
{
	private readonly MainMenuDialogView _view; //Field offset: 0x10
	private readonly ScreenOpenChecker _checker; //Field offset: 0x18

	public HideMainMenuDialogUpdater(MainMenuDialogView view, GlobalModel globalModel, MainMenuModel mainMenuModel) { }

	public override void Update() { }

}

