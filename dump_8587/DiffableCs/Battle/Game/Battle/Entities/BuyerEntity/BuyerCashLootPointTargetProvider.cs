namespace Game.Battle.Entities.BuyerEntity;

public class BuyerCashLootPointTargetProvider : TargetProvider
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x20
	private readonly BuyerCashLootNodeEntityModel _cashLootNodeEntityModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly BuyerCashLootPointTargetActions _actions; //Field offset: 0x38
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48

	public BuyerCashLootPointTargetProvider(GlobalModel globalModel, BuyerCashLootNodeEntityModel cashLootNodeEntityModel, BuyerCashLootPointTargetActions actions, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent) { }

	private bool CanTakeMoney(PlayerEntityModel player) { }

	protected virtual ITargetAction GetTargetAction() { }

}

