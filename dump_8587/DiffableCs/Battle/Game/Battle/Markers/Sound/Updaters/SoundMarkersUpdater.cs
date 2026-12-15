namespace Game.Battle.Markers.Sound.Updaters;

public class SoundMarkersUpdater : IUpdater
{
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x10
	private readonly MarkersModel _markersModel; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly SoundMarkerViewDescriptions _soundMarkerViewDescriptions; //Field offset: 0x30
	private readonly HashSet<SoundMarkerModel> _activeMarkers; //Field offset: 0x38
	private readonly HashSet<SoundMarkerModel> _removingMarkers; //Field offset: 0x40
	private bool _canCreateMarkers; //Field offset: 0x48

	public SoundMarkersUpdater(SoundMarkersModel soundMarkersModel, MarkersModel markersModel, GameSettingsModel gameSettingsModel, IBattleEntitiesModel battleEntitiesModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, IRegisterDisposable registerDisposable) { }

	private void CreateMarkers(bool isPlayerInVehicle) { }

	private void Dispose() { }

	private bool IsHidden(SoundMarkerModel marker, bool isPlayerInVehicle) { }

	private void RemoveMarkers(bool isPlayerInVehicle) { }

	public override void Update() { }

	private void UpdateShowTimes() { }

}

