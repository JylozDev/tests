namespace Game.MainMenu;

public class MainMenuCustomizationUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly MainMenuModel _mainMenuModel; //Field offset: 0x20
	private readonly MainMenuSceneView _sceneView; //Field offset: 0x28
	private readonly RegionConnectionModel _userRegionModel; //Field offset: 0x30
	private readonly CharacterCustomizationModel _customizationModel; //Field offset: 0x38
	private readonly CharacterCustomizationViewModel _maleCustomizationViewModel; //Field offset: 0x40
	private readonly CharacterCustomizationViewModel _femaleCustomizationViewModel; //Field offset: 0x48
	private readonly IUpdater _updater; //Field offset: 0x50

	public MainMenuCustomizationUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, MainMenuModel mainMenuModel, MainMenuSceneView sceneView, IRegisterDisposable disposable) { }

	public override void Update() { }

}

