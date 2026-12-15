namespace Game.Battle.EntityModel.Plot.RentDialog;

public class ResetRentPlotInfoDialogUpdater : IUpdater
{
	private readonly int _spotIndex; //Field offset: 0x10
	private readonly RentPlotDialogModel _dialogModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20

	public ResetRentPlotInfoDialogUpdater(int spotIndex, RentPlotDialogModel dialogModel, BattleModel battleModel) { }

	public override void Update() { }

}

