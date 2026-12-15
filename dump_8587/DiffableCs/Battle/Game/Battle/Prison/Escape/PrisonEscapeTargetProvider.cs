namespace Game.Battle.Prison.Escape;

public class PrisonEscapeTargetProvider : TargetActionsProvider
{
	private readonly PrisonEscapeTargetActions _targetActions; //Field offset: 0x20
	private readonly TutorialModel _tutorialModel; //Field offset: 0x28
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x30

	public PrisonEscapeTargetProvider(PrisonEscapeTargetActions targetActions, TutorialModel tutorialModel, LocalizationKeys localizationKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

