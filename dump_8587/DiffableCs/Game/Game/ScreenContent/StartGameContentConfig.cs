namespace Game.ScreenContent;

public class StartGameContentConfig : IScreenContentConfig
{
	private readonly ScreenManager _screenManager; //Field offset: 0x10
	private readonly IListLoadedContent _startGame; //Field offset: 0x18

	public override IEnumerable<ILoadedContent> Content
	{
		 get { } //Length: 70
	}

	public StartGameContentConfig(GlobalModel globalModel, ViewContainer viewContainer, ScreenManager screenManager) { }

	public override IDisposable CreateUpdater() { }

	public override IEnumerable<ILoadedContent> get_Content() { }

	public override bool IsContentActual(ILoadScreen screen) { }

}

