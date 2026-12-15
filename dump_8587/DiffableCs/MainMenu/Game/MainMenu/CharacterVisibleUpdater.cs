namespace Game.MainMenu;

public class CharacterVisibleUpdater : IUpdater
{
	private readonly GameObject _characterPlaceholder; //Field offset: 0x10
	private readonly MainMenuModel _mainMenuModel; //Field offset: 0x18
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x20
	private readonly SettingsDialogModel _settingsDialogModel; //Field offset: 0x28

	public CharacterVisibleUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel, GameObject characterPlaceholder) { }

	private bool IsDialogActive() { }

	public override void Update() { }

}

