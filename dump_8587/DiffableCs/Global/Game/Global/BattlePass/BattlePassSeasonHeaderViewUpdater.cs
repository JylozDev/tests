namespace Game.Global.BattlePass;

public class BattlePassSeasonHeaderViewUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly BattlePassViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly BattlePassSeasonHeaderView _view; //Field offset: 0x20
	private BattlePassDescription _battlePass; //Field offset: 0x28

	public BattlePassSeasonHeaderViewUpdater(INow now, BattlePassViewDescriptions viewDescriptions, BattlePassSeasonHeaderView view) { }

	public override void Update() { }

}

