namespace Game.Battle.Interaction.Custom;

public class CustomInteractionTargetProvider : TargetProvider
{
	private readonly CustomInteractionTargetActions _actions; //Field offset: 0x20
	private readonly CustomInteractionView _view; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public CustomInteractionTargetProvider(CustomInteractionTargetActions actions, CustomInteractionView view, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

