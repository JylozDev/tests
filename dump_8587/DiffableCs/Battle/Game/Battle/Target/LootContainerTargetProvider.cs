namespace Game.Battle.Target;

public class LootContainerTargetProvider : TargetActionsProvider
{
	private readonly LootContainerTargetActions _targetActions; //Field offset: 0x20
	private readonly IPrimitiveModel<Boolean> _hasCargo; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38

	public LootContainerTargetProvider(LootContainerTargetActions targetActions, IPrimitiveModel<Boolean> hasCargo, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

