namespace Game.Battle.ClanBattle;

public class ClanBattleZoneViewUpdater : IUpdater
{
	private const float _collPosOffset = 0,25; //Field offset: 0x0
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x10
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x18
	private readonly LocationDescription _location; //Field offset: 0x20
	private ClanBattlePhaseDescription _oldPhase; //Field offset: 0x28
	private readonly PooledLoadedComponentContent<Transform> _wallTemplate; //Field offset: 0x30
	private readonly List<IDisposableContent`1<Transform>> _walls; //Field offset: 0x38

	public ClanBattleZoneViewUpdater(ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, ClanBattleModel clanBattleModel, LocationDescription location, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateTeamZone(LocationClanBattleTeamZoneDescription teamZoneDescription) { }

	private void CreateWall(Vector3 position, float angle, float y, float x) { }

	private void CreateZone() { }

	private void Dispose() { }

	public override void Update() { }

}

