namespace Game.Battle.EntityModel.Door;

public class LocationDoorTargetProvider : TargetProvider
{
	private readonly HintTipKeys _hintTipKeys; //Field offset: 0x20
	private readonly LocationDoorEntityModel _entityModel; //Field offset: 0x28
	private readonly UnityRaycastTargetOptions _raycastTargetOptions; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly LocationDoorTargetActions _actions; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private readonly LocalizedString _breachUnavailableByItem; //Field offset: 0x58
	private readonly BreachEntityModel _breachEntity; //Field offset: 0x60

	public LocationDoorTargetProvider(BattleModel battleModel, HintTipKeys hintTipKeys, BattleScreenContent screenContent, LocationDoorEntityModel entityModel, LocationDoorTargetActions actions) { }

	private ITargetAction GetMultiUnlockAction(bool hasCargoInHands, bool inKnockout) { }

	protected virtual ITargetAction GetTargetAction() { }

	private ITargetAction GetUnlockAction(bool hasCargoInHands, bool inKnockout) { }

	private ITargetAction GetUnlockStateTargetAction() { }

	private ITargetAction GetUnlockWithKeyAction(InventoryItemDescription requirementItem, bool hasCargoInHands, bool isKnockout, PlayerClientModel player) { }

}

