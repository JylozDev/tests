namespace Game.Battle.UiUpdater;

public class PingMarkerUpdater : IUpdater
{
	private readonly PlayerPingMarkModel _playerPingMarkModel; //Field offset: 0x10
	private readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x18
	private readonly MarkersModel _markersModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private IMarkerModel _markerModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38
	private long _oldTs; //Field offset: 0x40

	public PingMarkerUpdater(PlayerPingMarkModel playerPingMarkModel, MarkerViewDescriptions markerViewDescriptions, MarkersModel markersModel, INow now, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

