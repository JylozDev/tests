namespace Game.Battle.Tutorial;

public class BattleTutorialQuestViewUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly TutorialStepViewDescriptions _tutorialStepViewDescriptions; //Field offset: 0x28
	private readonly AchievementViewDescriptions _achievementViewDescriptions; //Field offset: 0x30
	private readonly QuestTutorialView _questView; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40
	private TutorialStepDescription _tutorialStep; //Field offset: 0x48
	private bool _isVisible; //Field offset: 0x50
	private Nullable<Int32> _tutorialSubStep; //Field offset: 0x54
	private bool _isDebtActive; //Field offset: 0x5C

	public BattleTutorialQuestViewUpdater(TutorialModel tutorialModel, RegionUserBattleRoomModel battleRoomModel, BattleModel battleModel, QuestTutorialView questView, GlobalScreenContent globalScreenContent, GlobalUISoundModel uiSoundModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	private void HideQuest() { }

	private bool IsDebtActive() { }

	private bool IsVisible() { }

	public override void Update() { }

	private void UpdateQuestView(TutorialStepDescription tutorialStep) { }

}

