namespace Game.Battle.CustomizationInteraction;

public class CustomizationInteractionTargetProvider : TargetActionsProvider
{
	private readonly CustomizationInteractionTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public CustomizationInteractionTargetProvider(CustomizationInteractionTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

