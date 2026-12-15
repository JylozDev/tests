namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderTargetProvider : TargetProvider
{
	private readonly BreakableColliderTargetActions _targetActions; //Field offset: 0x20
	private readonly BreakableColliderSetModel _breakableColliderSetModel; //Field offset: 0x28
	private readonly BreakableColliderModel _breakableColliderModel; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly int _index; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48
	private readonly UseHintViewDescription _useHintViewDescription; //Field offset: 0x50
	private ITargetAction _previousAction; //Field offset: 0x58

	public BreakableColliderTargetProvider(BreakableColliderTargetActions targetActions, BreakableColliderSetModel breakableColliderSetModel, BreakableColliderModel breakableColliderModel, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, UseHintViewDescription useHintViewDescription) { }

	protected virtual ITargetAction GetTargetAction() { }

	private void SetAlarmPictogram() { }

}

