namespace Game.Battle.UiUpdater;

public class CustomMarkerViewUpdater : IUpdater
{
	private const float Epsilon = 0,001; //Field offset: 0x0
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x10
	private readonly IMarkersModel _markersModel; //Field offset: 0x18
	private readonly CompassMarkersModel _compassMarkersModel; //Field offset: 0x20
	private readonly PlayerMapMarkModel _playerMapMarkModel; //Field offset: 0x28
	private readonly PartyModel _partyModel; //Field offset: 0x30
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly MapMarkerViewDescription _mapMarkerViewCustomMarkerDescription; //Field offset: 0x40
	private Vector3 _pos; //Field offset: 0x48
	private bool _isVisible; //Field offset: 0x54
	private bool _hasParty; //Field offset: 0x55
	private IMapMarkerModel _mapMarkerModel; //Field offset: 0x58
	private IMarkerModel _markerModel; //Field offset: 0x60
	private CompassMarkerModel _compassMarkerModel; //Field offset: 0x68

	public CustomMarkerViewUpdater(BattleModel battleModel, PartyModel partyModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

