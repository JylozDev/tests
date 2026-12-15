namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench.Slot;

public class CargoProductionWorkbenchSlotTargetProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CargoProductionWorkbenchSlotTargetActions _actions; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x30
	private ITargetAction _action; //Field offset: 0x38

	public CargoProductionWorkbenchSlotTargetProvider(BattleModel battleModel, CargoProductionWorkbenchSlotTargetActions actions, UnavailableTargetActionsKeys unavailable) { }

	protected virtual ITargetAction GetTargetAction() { }

}

