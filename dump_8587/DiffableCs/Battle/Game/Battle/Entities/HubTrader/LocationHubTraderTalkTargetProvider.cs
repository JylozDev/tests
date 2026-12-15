namespace Game.Battle.Entities.HubTrader;

public class LocationHubTraderTalkTargetProvider : TargetActionsProvider
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly DefaultTalkTargetActions _actions; //Field offset: 0x30
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly TalkDescription _talk; //Field offset: 0x48
	private readonly LocalizedString _talkInappropriateRoleNotify; //Field offset: 0x50

	public LocationHubTraderTalkTargetProvider(GlobalModel globalModel, BattleModel battleModel, DefaultTalkTargetActions actions, BattleScreenContent content, TalkDescription talk, LocalizedString targetLennyName) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

