namespace Game.Battle.Entities.Car;

public class CarUpgradesHolderTargetHintUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public CarUpgradesHolderTargetHintUpdater <>4__this; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly TargetHintObjectsModel _targetHintModel; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly SettlementModel _settlementModel; //Field offset: 0x30
	private readonly int _entityId; //Field offset: 0x38
	private readonly ITargetObject _targetObject; //Field offset: 0x40
	private bool _isVisible; //Field offset: 0x48

	public CarUpgradesHolderTargetHintUpdater(BattleModel battleModel, int entityId, ITargetObject targetObject, IRegisterDisposable registerDisposable) { }

	private bool IsPlayerVehicle() { }

	public override void Update() { }

}

