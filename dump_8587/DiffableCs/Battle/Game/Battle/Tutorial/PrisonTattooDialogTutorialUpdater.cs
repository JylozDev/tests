namespace Game.Battle.Tutorial;

public class PrisonTattooDialogTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly TalkDialogModel _talkDialogModel; //Field offset: 0x18
	private readonly ComputedLocationDescription _computedLocationDescription; //Field offset: 0x20
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x28
	private readonly TattooUnlockDialogModel _tattooUnlockDialogModel; //Field offset: 0x30
	private readonly ScreenVisibilityTracker _tattooUnlockDialogTracker; //Field offset: 0x38
	private readonly ScreenVisibilityTracker _reputationDialogTracker; //Field offset: 0x40
	private int _talkEntityId; //Field offset: 0x48
	private LocationTattooUnlockDescription _tattooUnlockDescription; //Field offset: 0x50
	private bool _isTattooUnlockInProgress; //Field offset: 0x58

	public PrisonTattooDialogTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, ReputationDialogModel reputationDialogModel, TattooUnlockDialogModel tattooUnlockDialogModel) { }

	public override void Update() { }

	private void UpdateReputationDialog() { }

}

