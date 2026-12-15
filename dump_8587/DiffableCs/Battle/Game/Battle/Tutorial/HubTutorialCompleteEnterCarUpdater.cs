namespace Game.Battle.Tutorial;

public class HubTutorialCompleteEnterCarUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly TutorialModel _tutorialModel; //Field offset: 0x18

	public HubTutorialCompleteEnterCarUpdater(BattleModel battleModel, TutorialModel tutorialModel) { }

	public override void Update() { }

}

