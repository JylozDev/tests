namespace Game.Battle.Entities.Building.SecurityPanel;

public class SecurityPanelTargetProvider : TargetProvider
{
	private readonly SecurityPanelModel _panelModel; //Field offset: 0x20
	private readonly SecurityPanelTargetActions _actions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly UnityRaycastTargetOptions _targetOptions; //Field offset: 0x40

	public SecurityPanelTargetProvider(SecurityPanelModel panelModel, SecurityPanelTargetActions actions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

