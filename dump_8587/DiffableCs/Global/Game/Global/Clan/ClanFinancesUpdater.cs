namespace Game.Global.Clan;

public class ClanFinancesUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanFinancesView _view; //Field offset: 0x18

	public ClanFinancesUpdater(ClanModel clanModel, CoinsAccessModel coinsAccessModel, ClanFinancesView view) { }

	public override void Update() { }

}

