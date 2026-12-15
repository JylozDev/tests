namespace Game.Battle.Tutorial;

public class CityStoleLootTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18

	public CityStoleLootTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel) { }

	private bool HasSomethingValuableForTutorial(BattleCharacterPrivateModel battleCharacterPrivateModel) { }

	private bool IsValuableForTutorial(IInventoryItemModel itemModel) { }

	public override void Update() { }

}

