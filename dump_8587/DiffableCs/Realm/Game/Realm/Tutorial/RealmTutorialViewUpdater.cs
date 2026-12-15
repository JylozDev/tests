namespace Game.Realm.Tutorial;

public class RealmTutorialViewUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly TutorialStepViewDescriptions _tutorialStepViewDescriptions; //Field offset: 0x28
	private readonly QuestTutorialView _questView; //Field offset: 0x30
	private readonly Location _hubSelection; //Field offset: 0x38
	private readonly Location _citySelection; //Field offset: 0x40
	private TutorialStepDescription _tutorialStep; //Field offset: 0x48
	private readonly AchievementViewDescriptions _achievementViewDescriptions; //Field offset: 0x50

	public RealmTutorialViewUpdater(TutorialModel tutorialModel, GlobalUISoundModel uiSoundModel, RealmModel realmModel, GlobalScreenContent globalScreenContent, QuestTutorialView questView, IRegisterDisposable registerDisposable) { }

	private void ClearAttentionView() { }

	private void HideQuest() { }

	private void SetAttentionView(RealmSelection selection, TutorialStepDescription tutorialStep) { }

	public override void Update() { }

	private void UpdateAttentionView(TutorialStepDescription tutorialStep) { }

	private void UpdateTutorialQuestView(TutorialStepDescription tutorialStep) { }

}

