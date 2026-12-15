namespace Game.Battle.UiUpdater;

public class PartyMarkUpdater : IUpdater
{
	private readonly PartyMemberModel _partyMemberModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x20
	private readonly IMarkersModel _markersModel; //Field offset: 0x28
	private readonly CompassMarkersModel _compassMarkersModel; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly MapMarkerViewDescription _mapMarkerViewCustomMarkerDescription; //Field offset: 0x40
	private IMapMarkerModel _mapMarkerModel; //Field offset: 0x48
	private bool _isVisible; //Field offset: 0x50
	private Vector3 _pos; //Field offset: 0x54
	private readonly float _exp; //Field offset: 0x60
	private PartyMarkerModel _markerModel; //Field offset: 0x68
	private CompassPartyMarkerModel _compassMarkerModel; //Field offset: 0x70

	public PartyMarkUpdater(PartyMemberModel partyMemberModel, BattleModel battleModel, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

