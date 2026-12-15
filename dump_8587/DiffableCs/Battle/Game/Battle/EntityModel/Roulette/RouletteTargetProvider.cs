namespace Game.Battle.EntityModel.Roulette;

public class RouletteTargetProvider : TargetActionsProvider
{
	private readonly RouletteTargetActions _actions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public RouletteTargetProvider(RouletteTargetActions actions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

