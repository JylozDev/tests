namespace Game.Battle.DialogInteraction;

public class DialogInteractionTargetProvider : TargetActionsProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly DialogInteractionTargetActions _targetAction; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public DialogInteractionTargetProvider(IBattleEntitiesModel battleEntitiesModel, DialogInteractionTargetActions targetAction, UnavailableTargetActionsKeys unavailableKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

