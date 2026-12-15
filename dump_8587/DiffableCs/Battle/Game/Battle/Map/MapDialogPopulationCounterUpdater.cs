namespace Game.Battle.Map;

public class MapDialogPopulationCounterUpdater : IUpdater
{
	private readonly MapCounterPopulationView _counterPopulation; //Field offset: 0x10
	private readonly SettlementModel _settlementModel; //Field offset: 0x18
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x20
	private readonly IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> _plotSlot; //Field offset: 0x28
	private bool _wasSettlement; //Field offset: 0x30
	private int _settlementPopulation; //Field offset: 0x34

	public MapDialogPopulationCounterUpdater(MapCounterPopulationView counterPopulation, SettlementModel settlementModel, RealmBattleStateModel realmBattleStateModel) { }

	private int GetSettlementPopulation() { }

	public override void Update() { }

}

