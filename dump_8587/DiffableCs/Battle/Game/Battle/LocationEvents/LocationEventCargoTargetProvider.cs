namespace Game.Battle.LocationEvents;

public class LocationEventCargoTargetProvider : TargetProvider
{
	private readonly LocationEventCargoTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public LocationEventCargoTargetProvider(LocationEventCargoTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

