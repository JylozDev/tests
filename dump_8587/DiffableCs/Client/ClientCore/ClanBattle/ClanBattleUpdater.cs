namespace ClientCore.ClanBattle;

public class ClanBattleUpdater : IClientUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly ClanBattleTeamZonesModel _clanBattleTeamZonesModel; //Field offset: 0x18
	private ClanBattlePhaseDescription _oldPhase; //Field offset: 0x20

	public ClanBattleUpdater(ClanBattleModel clanBattleModel, ClanBattleTeamZonesModel clanBattleTeamZonesModel) { }

	public override void Update() { }

}

