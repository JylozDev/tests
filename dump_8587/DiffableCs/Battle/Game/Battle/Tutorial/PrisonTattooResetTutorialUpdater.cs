namespace Game.Battle.Tutorial;

public class PrisonTattooResetTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly TalkDialogModel _talkDialogModel; //Field offset: 0x18
	private readonly ComputedLocationDescription _computedLocationDescription; //Field offset: 0x20
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x28
	private readonly TattooUnlockDialogModel _tattooUnlockDialogModel; //Field offset: 0x30
	private readonly ScreenVisibilityTracker _awardDialogTracker; //Field offset: 0x38

	public PrisonTattooResetTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, ReputationDialogModel reputationDialogModel, TattooUnlockDialogModel tattooUnlockDialogModel) { }

	private bool IsTattooMasterTalk() { }

	private void ResetStep() { }

	public override void Update() { }

}

