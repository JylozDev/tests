namespace Game.Global.Analytics;

public class GraphicsSettingsPerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private bool _isFirstEventSent; //Field offset: 0x20
	private bool _gameSettingIsDirty; //Field offset: 0x21

	public GraphicsSettingsPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, GlobalModel globalModel) { }

	private static int ConvertFrameRate(FrameRateSetting frameRate) { }

	private void SendEvent(GameSetting setting) { }

	public override void Update() { }

}

