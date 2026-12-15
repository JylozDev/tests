namespace Game.Battle.Tutorial;

public class CityEnterTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18

	public CityEnterTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel) { }

	public override void Update() { }

}

