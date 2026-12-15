namespace Game.MainMenu;

public class MainMenuSelectedGenderViewUpdater : IUpdater
{
	private readonly ICustomizationModel _customization; //Field offset: 0x10
	private readonly StateElementBase _mainMenuCustomizationState; //Field offset: 0x18

	public MainMenuSelectedGenderViewUpdater(ICustomizationModel customization, StateElementBase mainMenuCustomizationState) { }

	public override void Update() { }

}

