namespace Game.Battle.Inventory.DirtyCashIncome;

public class DirtyCashIncomeModelUpdater : IUpdater
{
	private readonly DirtyCashIncomeModel _dirtyCashIncomeModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18

	public DirtyCashIncomeModelUpdater(DirtyCashIncomeModel dirtyCashIncomeModel, TimeModel timeModel) { }

	public override void Update() { }

}

