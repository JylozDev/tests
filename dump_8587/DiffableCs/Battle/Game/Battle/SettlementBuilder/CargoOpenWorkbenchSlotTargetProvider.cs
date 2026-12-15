namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchSlotTargetProvider : TargetProvider
{
	private readonly int _slotEntityId; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly CargoOpenWorkbenchSlotTargetActions _actions; //Field offset: 0x38
	private readonly CargoOpenWorkbenchSlotModel _slot; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x48
	private readonly INow _serverNow; //Field offset: 0x50
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x58
	private ITargetAction _action; //Field offset: 0x60

	public CargoOpenWorkbenchSlotTargetProvider(int slotEntityId, BattleModel battleModel, CargoOpenWorkbenchSlotTargetActions actions, CargoOpenWorkbenchSlotModel slot, UnavailableTargetActionsKeys unavailable) { }

	protected virtual ITargetAction GetTargetAction() { }

}

