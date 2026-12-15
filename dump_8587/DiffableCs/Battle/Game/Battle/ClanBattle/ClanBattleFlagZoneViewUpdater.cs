namespace Game.Battle.ClanBattle;

public class ClanBattleFlagZoneViewUpdater : IUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly LocationDescription _location; //Field offset: 0x18
	private readonly PooledLoadedComponentContent<Transform> _wallTemplate; //Field offset: 0x20
	private readonly ClanBattleViewDescription _clanBattleViewDescription; //Field offset: 0x28
	private readonly List<IDisposableContent`1<Transform>> _walls; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38

	public ClanBattleFlagZoneViewUpdater(ClanBattleModel clanBattleModel, LocationDescription location, BattleScreenContent battleScreenContent, ClanBattleViewDescription clanBattleViewDescription, IRegisterDisposable registerDisposable) { }

	private void CreateTeamZone(LocationClanBattleConquestObjectDescription conquestObjectDescription) { }

	private void CreateWall(Vector3 position, float angle, float x) { }

	private void CreateZone() { }

	private void Dispose() { }

	public override void Update() { }

}

