namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterTrunkTargetProvider : TargetProvider
{
	private readonly HelicopterTrunkTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly HelicopterModel _helicopterModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public HelicopterTrunkTargetProvider(HelicopterTrunkTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, HelicopterModel helicopterModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

