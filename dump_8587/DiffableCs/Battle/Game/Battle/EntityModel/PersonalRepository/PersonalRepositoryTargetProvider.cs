namespace Game.Battle.EntityModel.PersonalRepository;

public class PersonalRepositoryTargetProvider : TargetActionsProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly TutorialModel _tutorialModel; //Field offset: 0x28
	private readonly PersonalRepositoryTargetActions _actions; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public PersonalRepositoryTargetProvider(BattleModel battleModel, TutorialModel tutorialModel, PersonalRepositoryTargetActions actions, BattleScreenContent battleScreenContent) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

