namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchScreenAttentionUpdater : IUpdater
{
	private readonly CargoExchangeWorkbenchSlotModel _model; //Field offset: 0x10
	private readonly IScreenModel _dialogModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public CargoExchangeWorkbenchScreenAttentionUpdater(CargoExchangeWorkbenchSlotModel model, IScreenModel dialogModel, INow now) { }

	public override void Update() { }

}

