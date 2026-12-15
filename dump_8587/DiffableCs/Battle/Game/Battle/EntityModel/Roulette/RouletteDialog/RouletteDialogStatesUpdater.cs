namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogStatesUpdater : IUpdater
{
	private readonly RouletteModel _rouletteModel; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly RouletteDialogView _view; //Field offset: 0x28

	public RouletteDialogStatesUpdater(RouletteModel rouletteModel, InventoryDialogModel inventoryDialogModel, INow now, RouletteDialogView view) { }

	public override void Update() { }

}

