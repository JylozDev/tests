namespace Game.Battle.Entities.Car;

public class CarTrunkTargetProvider : TargetProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly CarTrunkTargetActions _targetActions; //Field offset: 0x28
	private readonly BreachStateEntityModel _breachStateEntityModel; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly CarInventoryModel _carInventoryModel; //Field offset: 0x40
	private readonly CarModel _carServerModel; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private readonly IEnumerable<InventoryItemDescription> _vehicleTrunkBreachItems; //Field offset: 0x58
	private readonly LocalizedString _breachUnavailableByItem; //Field offset: 0x60
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x68
	private readonly BattleModeDescription _battleMode; //Field offset: 0x70
	private readonly ClanModel _clanModel; //Field offset: 0x78

	public CarTrunkTargetProvider(GlobalModel globalModel, BattleModel battleModel, CarTrunkTargetActions targetActions, BreachStateEntityModel breachStateEntityModel, IBattleEntitiesModel battleEntitiesModel, CarInventoryModel carInventoryModel, CarModel carServerModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent) { }

	protected virtual ITargetAction GetTargetAction() { }

	private void UpdateBreachTrunk(bool isKnocked) { }

}

