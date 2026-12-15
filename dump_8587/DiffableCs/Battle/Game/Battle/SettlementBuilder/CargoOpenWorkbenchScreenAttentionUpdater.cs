namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchScreenAttentionUpdater : IUpdater
{
	private readonly CargoOpenWorkbenchSlotModel _slot; //Field offset: 0x10
	private readonly IScreenModel _dialogModel; //Field offset: 0x18

	public CargoOpenWorkbenchScreenAttentionUpdater(CargoOpenWorkbenchSlotModel slot, IScreenModel dialogModel) { }

	public override void Update() { }

}

