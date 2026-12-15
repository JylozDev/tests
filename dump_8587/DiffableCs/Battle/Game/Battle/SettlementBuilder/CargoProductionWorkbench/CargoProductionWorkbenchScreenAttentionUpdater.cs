namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

internal class CargoProductionWorkbenchScreenAttentionUpdater : IUpdater
{
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x10
	private readonly IScreenModel _dialogModel; //Field offset: 0x18

	public CargoProductionWorkbenchScreenAttentionUpdater(CargoProductionWorkbenchModel model, IScreenModel dialogModel) { }

	public override void Update() { }

}

