namespace Game.ScreenContent;

public interface IScreenContentConfig
{

	public IEnumerable<ILoadedContent> Content
	{
		 get { } //Length: 0
	}

	public IDisposable CreateUpdater() { }

	public IEnumerable<ILoadedContent> get_Content() { }

	public bool IsContentActual(ILoadScreen screen) { }

}

