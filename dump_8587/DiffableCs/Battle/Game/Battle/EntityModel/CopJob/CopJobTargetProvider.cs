namespace Game.Battle.EntityModel.CopJob;

public class CopJobTargetProvider : TargetActionsProvider
{
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly CopJobTargetActions _actions; //Field offset: 0x30
	private readonly CopJobView _view; //Field offset: 0x38
	private readonly LocalizedString _talkInappropriateRoleNotify; //Field offset: 0x40
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x58
	private readonly bool _hasPoliceBadgeRepository; //Field offset: 0x60
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x68

	public CopJobTargetProvider(GlobalModel globalModel, BattleModel battleModel, CopJobTargetActions actions, BattleScreenContent content, CopJobView view, InteractRaycastModel interactRaycastModel) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private void ValidateChangeRoleAction(TargetAction action) { }

	private void ValidateGetCopPaidAction(BattleCharacterModel player) { }

	private void ValidateManageEquipAction(BattleCharacterModel player) { }

	private void ValidatePoliceBadgeRepositoryAction(BattleCharacterModel player) { }

}

