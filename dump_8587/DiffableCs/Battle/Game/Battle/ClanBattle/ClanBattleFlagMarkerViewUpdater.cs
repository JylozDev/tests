namespace Game.Battle.ClanBattle;

public class ClanBattleFlagMarkerViewUpdater : IUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly LocationDescription _location; //Field offset: 0x18
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x20
	private readonly MarkersModel _markersModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38
	private ClanBattleTeamDescription _myTeam; //Field offset: 0x40
	private CapturePointMarkerModel _markerModel; //Field offset: 0x48

	public ClanBattleFlagMarkerViewUpdater(ClanBattleModel clanBattleModel, LocationDescription location, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	private void CreateOrRemoveMarker() { }

	private void Dispose() { }

	public override void Update() { }

	private void UpdateStatusMarker() { }

}

