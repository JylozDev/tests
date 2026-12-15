namespace Game.Battle.EntityModel.CharacterLaunderer;

public class DefaultTalkTargetProvider : TargetActionsProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly DefaultTalkTargetActions _actions; //Field offset: 0x28
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly TalkDescription _talk; //Field offset: 0x40
	private readonly LocalizedString _talkInappropriateRoleNotify; //Field offset: 0x48

	public DefaultTalkTargetProvider(BattleModel battleModel, DefaultTalkTargetActions actions, BattleScreenContent content, TalkDescription talk, LocalizedString targetLennyName) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

