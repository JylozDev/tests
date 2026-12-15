namespace Game.MainMenu;

public class MainMenuLoadingModelUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ISkinLoadingModel _maleLoadingModel; //Field offset: 0x18
	private readonly ISkinLoadingModel _femaleLoadingModel; //Field offset: 0x20
	private bool _initialized; //Field offset: 0x28

	public MainMenuLoadingModelUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel) { }

	private bool IsSelectedCharacterLoaded() { }

	public override void Update() { }

}

