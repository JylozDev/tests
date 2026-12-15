namespace Game.MainMenu;

public class MainMenuViewEnableUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly MainMenuSceneView _mainMenuScreenView; //Field offset: 0x18
	private bool _isEnabled; //Field offset: 0x20

	public MainMenuViewEnableUpdater(GlobalModel globalModel, MainMenuSceneView mainMenuSceneView) { }

	private bool IsMainCameraEnabled() { }

	public override void Update() { }

}

