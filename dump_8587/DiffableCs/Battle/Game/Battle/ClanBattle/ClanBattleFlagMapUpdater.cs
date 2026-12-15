namespace Game.Battle.ClanBattle;

public class ClanBattleFlagMapUpdater : IUpdater
{
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x10
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x18
	private readonly LocationDescription _location; //Field offset: 0x20
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private StaticMapMarkerModel _flagMarkerModel; //Field offset: 0x38
	private ClanBattleTeamDescription _oldTeam; //Field offset: 0x40
	private LocationClanBattleConquestObjectDescription _oldObjectDescription; //Field offset: 0x48
	private ClanBattlePhaseDescription _phase; //Field offset: 0x50

	public ClanBattleFlagMapUpdater(MapMarkersModel mapMarkersModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, IRegisterDisposable registerDisposable, LocationDescription location, ClanBattleModel clanBattleModel, BattleScreenContent battleScreenContent) { }

	private void Dispose() { }

	public override void Update() { }

}

