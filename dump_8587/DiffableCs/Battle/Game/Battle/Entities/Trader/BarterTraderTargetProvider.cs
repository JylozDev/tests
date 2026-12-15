namespace Game.Battle.Entities.Trader;

public class BarterTraderTargetProvider : TargetActionsProvider
{
	private readonly BarterTraderTargetActions _actions; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x40
	private readonly BarterTraderView _view; //Field offset: 0x48
	private readonly LocalizedString _talkInappropriateRoleNotify; //Field offset: 0x50

	public BarterTraderTargetProvider(BarterTraderTargetActions actions, BattleModel battleModel, BattleScreenContent content, BattleModeDescription battleModeDescription, BarterTraderView view, LocationBarterTraderDescription barterTraderDescription) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private LocalizedString GetInvalidDescription(BattleCharacterModel player) { }

	private void ValidateBarter(BattleCharacterModel player, List<ITargetAction> actions) { }

	private void ValidateTalk(BattleCharacterModel player, List<ITargetAction> actions) { }

}

