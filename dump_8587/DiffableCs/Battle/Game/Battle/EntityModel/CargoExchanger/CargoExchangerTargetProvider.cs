namespace Game.Battle.EntityModel.CargoExchanger;

public class CargoExchangerTargetProvider : TargetProvider
{
	private readonly CargoExchangerEntityModel _exchangerEntityModel; //Field offset: 0x20
	private readonly UnityRaycastTargetOptions _raycastTargetOptions; //Field offset: 0x28
	private readonly CargoExchangerTargetActions _actions; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x48
	private readonly GlobalModel _globalModel; //Field offset: 0x50
	private ITargetAction _targetAction; //Field offset: 0x58

	public CargoExchangerTargetProvider(BattleModel battleModel, BattleScreenContent screenContent, CargoExchangerEntityModel exchangerEntityModel, CargoExchangerTargetActions actions, GlobalModel globalModel) { }

	private bool CanArrest() { }

	private bool CanPutCargo() { }

	private bool CanTakeMoney(PlayerEntityModel player) { }

	private TargetAction GetTakeTargetAction(PlayerEntityModel player) { }

	protected virtual ITargetAction GetTargetAction() { }

	private bool HasCargoInCar() { }

	private bool HasMoneyInCar() { }

}

