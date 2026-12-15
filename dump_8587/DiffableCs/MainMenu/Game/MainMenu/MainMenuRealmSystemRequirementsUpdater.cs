namespace Game.MainMenu;

public class MainMenuRealmSystemRequirementsUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x18
	private readonly MainMenuModalDialogFactory _dialogFactory; //Field offset: 0x20

	public MainMenuRealmSystemRequirementsUpdater(GlobalModel globalModel, NetworkStatusModel networkStatusModel, MainMenuModalDialogFactory dialogFactory) { }

	private bool IsOtherModalDialogOpened() { }

	public override void Update() { }

}

