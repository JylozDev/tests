namespace Game.Battle.ClanBattle;

public class ClanBattleTeamsProgressViewUpdater : IUpdater
{
	private readonly ClanBattleTeamsCacheModel _teamsCacheModel; //Field offset: 0x10
	private readonly ClanBattleTeamsProgressView _view; //Field offset: 0x18
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x20

	public ClanBattleTeamsProgressViewUpdater(ClanBattleTeamsCacheModel teamsCacheModel, ClanBattleTeamsProgressView view, ClanBattleModel clanBattleModel) { }

	public override void Update() { }

}

