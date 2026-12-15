namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench.Slot;

public class CargoExchangeWorkbenchSlotTargetProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CargoExchangeWorkbenchSlotTargetActions _actions; //Field offset: 0x28
	private readonly CargoExchangeWorkbenchSlotModel _slotModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x38

	public CargoExchangeWorkbenchSlotTargetProvider(BattleModel battleModel, CargoExchangeWorkbenchSlotTargetActions actions, CargoExchangeWorkbenchSlotModel slotModel, UnavailableTargetActionsKeys unavailable) { }

	protected virtual ITargetAction GetTargetAction() { }

}

