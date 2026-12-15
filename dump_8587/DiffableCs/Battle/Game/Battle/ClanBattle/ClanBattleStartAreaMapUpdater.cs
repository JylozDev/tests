namespace Game.Battle.ClanBattle;

public class ClanBattleStartAreaMapUpdater : IUpdater
{
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x10
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x18
	private readonly LocationDescription _location; //Field offset: 0x20
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x28
	private AreaMapMarkerModel _flagMarkerModel; //Field offset: 0x30
	private ClanBattleTeamDescription _oldTeam; //Field offset: 0x38
	private LocationClanBattleConquestObjectDescription _oldObjectDescription; //Field offset: 0x40
	private ClanBattlePhaseDescription _phase; //Field offset: 0x48
	private IMapMarkerModel _myMapMarker; //Field offset: 0x50
	private IMapMarkerModel _enemyMapMarker; //Field offset: 0x58

	public ClanBattleStartAreaMapUpdater(MapMarkersModel mapMarkersModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, IRegisterDisposable registerDisposable, LocationDescription location, ClanBattleModel clanBattleModel, BattleScreenContent battleScreenContent) { }

	private IMapMarkerModel CreateZone(LocationClanBattleTeamZoneDescription zone, MapMarkerType markerType) { }

	private void Dispose() { }

	public override void Update() { }

}

