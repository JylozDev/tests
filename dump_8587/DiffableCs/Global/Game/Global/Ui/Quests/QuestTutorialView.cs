namespace Game.Global.UI.Quests;

public class QuestTutorialView : MonoBehaviour
{
	private const int _questWithProgress = 0; //Field offset: 0x0
	private const int _intermission = 1; //Field offset: 0x0
	private const int _complete = 2; //Field offset: 0x0
	[Header("Tutorial")]
	[SerializeField]
	private GameObject _tutorialContainer; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _tutorialText; //Field offset: 0x28
	[SerializeField]
	private TweenGroup _tutorialShownTweenGroup; //Field offset: 0x30
	[SerializeField]
	private TweenGroup _tutorialUpdateTweenGroup; //Field offset: 0x38
	[SerializeField]
	private List<SubStepView> _subStepViews; //Field offset: 0x40
	[SerializeField]
	private StateGroup _tutorialStateGroup; //Field offset: 0x48
	[SerializeField]
	private Image _icon; //Field offset: 0x50
	[SerializeField]
	private StateGameObject _iconStateGroup; //Field offset: 0x58

	public QuestTutorialView() { }

	public void HideSubSteps() { }

	public void HideTutorial() { }

	public void SetIcon(Sprite sprite) { }

	private void SetIconState(int state) { }

	public void SetIntermissionIcon() { }

	public void SetStepText(LocalizedString tutorialDescription) { }

	public void SetSubStep(int subStep) { }

	public void SetSubStepsText(Text[] subStepDescriptions) { }

	public void ShowTutorial() { }

	public void UpdateTutorial() { }

}

