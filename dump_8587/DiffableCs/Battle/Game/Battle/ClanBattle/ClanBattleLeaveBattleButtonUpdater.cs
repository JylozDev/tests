namespace Game.Battle.ClanBattle;

public class ClanBattleLeaveBattleButtonUpdater : IUpdater
{
	private readonly ClickButtonView _leaveButton; //Field offset: 0x10
	private readonly ClanBattlePhaseModel _phaseModel; //Field offset: 0x18

	public ClanBattleLeaveBattleButtonUpdater(ClickButtonView leaveButton, ClanBattlePhaseModel phaseModel) { }

	public override void Update() { }

}

