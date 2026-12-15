namespace Game.ScreenContent;

internal class RealmScreenContentConfig : IScreenContentConfig
{
	private readonly ScreenManager _screenManager; //Field offset: 0x10
	private readonly RealmScreenLoadedContent _realm; //Field offset: 0x18

	public override IEnumerable<ILoadedContent> Content
	{
		 get { } //Length: 125
	}

	public RealmScreenContentConfig(GlobalModel model, ViewContainer viewContainer, ScreenManager screenManager) { }

	public override IDisposable CreateUpdater() { }

	public override IEnumerable<ILoadedContent> get_Content() { }

	public override bool IsContentActual(ILoadScreen screen) { }

}

