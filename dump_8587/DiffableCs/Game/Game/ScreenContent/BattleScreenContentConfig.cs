namespace Game.ScreenContent;

internal class BattleScreenContentConfig : IScreenContentConfig
{
	private readonly ScreenManager _screenManager; //Field offset: 0x10
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x18
	private readonly IListLoadedContent _battle; //Field offset: 0x20

	public override IEnumerable<ILoadedContent> Content
	{
		 get { } //Length: 70
	}

	public BattleScreenContentConfig(GlobalModel globalModel, ViewContainer viewContainer, ScreenManager screenManager) { }

	public override IDisposable CreateUpdater() { }

	public override IEnumerable<ILoadedContent> get_Content() { }

	public override bool IsContentActual(ILoadScreen screen) { }

}

