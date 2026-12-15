namespace Game.Battle.Entities.Npc;

public class TraderTargetProvider : TargetActionsProvider
{
	private readonly NpcView _view; //Field offset: 0x20
	private readonly BattleNpcModel _npcModel; //Field offset: 0x28
	private readonly TraderTargetActions _traderTargetActions; //Field offset: 0x30
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48
	private readonly LocalizedString _talkInappropriateRoleNotify; //Field offset: 0x50

	public TraderTargetProvider(BattleModel battleModel, NpcView view, BattleNpcModel npcModel, TraderTargetActions traderTargetActions, BattleScreenContent battleScreenContent) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private bool GetTraderRequiredPlayerRole(TraderInventoryDescription traderInventory, out PlayerRoleDescription requiredRole) { }

}

