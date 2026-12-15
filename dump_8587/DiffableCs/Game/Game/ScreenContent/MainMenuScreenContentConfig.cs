namespace Game.ScreenContent;

internal class MainMenuScreenContentConfig : IScreenContentConfig
{
	private readonly ScreenManager _screenManager; //Field offset: 0x10
	private readonly MainMenuScreenLoadedContent _mainMenu; //Field offset: 0x18

	public override IEnumerable<ILoadedContent> Content
	{
		 get { } //Length: 125
	}

	public MainMenuScreenContentConfig(GlobalModel globalModel, ViewContainer viewContainer, ScreenManager screenManager) { }

	public override IDisposable CreateUpdater() { }

	public override IEnumerable<ILoadedContent> get_Content() { }

	public override bool IsContentActual(ILoadScreen screen) { }

}

