namespace Game.Global.Tutorial;

public class TutorialFinishUpdater : IUpdater
{
	private readonly TutorialFinishDialogModel _finishDialogModel; //Field offset: 0x10
	private readonly TutorialModel _tutorialModel; //Field offset: 0x18
	private bool _isTutorialActive; //Field offset: 0x20

	public TutorialFinishUpdater(TutorialFinishDialogModel finishDialogModel, TutorialModel tutorialModel) { }

	public override void Update() { }

}

