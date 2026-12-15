namespace Game.Battle.UiUpdater;

public class PerformanceInfoViewUpdater : IUpdater
{
	private const int _updatesPerSecond = 4; //Field offset: 0x0
	private readonly GameSettingsModel _gameSettingModel; //Field offset: 0x10
	private readonly NetworkConnectionStatusModel _networkModel; //Field offset: 0x18
	private readonly PerformanceInfoView _view; //Field offset: 0x20
	private float _deltaTimeSum; //Field offset: 0x28
	private int _frameCount; //Field offset: 0x2C
	private Nullable<Boolean> _isFpsEnabled; //Field offset: 0x30
	private Nullable<Boolean> _isPingEnabled; //Field offset: 0x32
	private Nullable<Boolean> _isPacketsEnabled; //Field offset: 0x34

	public PerformanceInfoViewUpdater(GameSettingsModel gameSettingModel, NetworkConnectionStatusModel networkModel, PerformanceInfoView view) { }

	private void SetVisibility(ref Nullable<Boolean>& value, bool newValue, GameObject panel) { }

	public override void Update() { }

	private void UpdateFps() { }

	private void UpdateNetwork() { }

	private void UpdateVisibility() { }

}

