namespace Game.Battle.Entities.WindowBlinds;

public class WindowBlindsTargetActionsProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly WindowBlindsEntityModel _entityModel; //Field offset: 0x28
	private readonly WindowBlindsTargetActions _targetActions; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public WindowBlindsTargetActionsProvider(IBattleEntitiesModel battleEntitiesModel, WindowBlindsEntityModel entityModel, WindowBlindsTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

