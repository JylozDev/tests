namespace Game.Battle.Entities.HubTrader;

public class IncompleteTutorialWrapTargetProvider : TargetActionsProvider
{
	private readonly TargetActionsProvider _targetActionsProvider; //Field offset: 0x20
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x28
	private readonly TutorialModel _tutorialModel; //Field offset: 0x30
	private readonly TargetAction _targetAction; //Field offset: 0x38

	public IncompleteTutorialWrapTargetProvider(TargetActionsProvider targetActionsProvider, UnavailableTargetActionsKeys unavailableKeys, TutorialModel tutorialModel, TargetAction targetAction) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

