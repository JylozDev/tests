namespace Game.Battle.EntityModel.SafeDoor;

public class SafeDoorTargetProvider : TargetProvider
{
	private readonly SafeDoorView _view; //Field offset: 0x20
	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly SafeDoorTargetActions _actions; //Field offset: 0x38
	private readonly ITargetObject _targetObject; //Field offset: 0x40
	private readonly TargetLocalizedItem _safeDoorTargetName; //Field offset: 0x48
	private readonly TargetLocalizedItem _drillTargetName; //Field offset: 0x50
	private readonly HintTipKeys _hintTipKeys; //Field offset: 0x58
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x60
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x68
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x70
	private readonly UnlockSafeDoorConfig _unlockSafeDoorConfig; //Field offset: 0x78
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"targetAction", "collider"})]
	private ValueTuple<ITargetAction, Collider> _wasTargetAndCollider; //Field offset: 0x80

	public SafeDoorTargetProvider(SafeDoorView view, SafeDoorModel safeDoorModel, BattleModel battleModel, SafeDoorTargetActions actions, BattleScreenContent battleScreenContent, ITargetObject targetObject, TargetLocalizedItem safeDoorTargetName, TargetLocalizedItem drillTargetName, HintTipKeys hintTipKeys) { }

	private ITargetAction GetRemoveDrillTargetAction(PlayerEntityModel player) { }

	private ITargetAction GetSetDrillTargetAction(PlayerEntityModel player) { }

	protected virtual ITargetAction GetTargetAction() { }

}

