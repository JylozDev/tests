namespace Game.Battle.Tutorial;

public class CityTutorialUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public CityTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, BecomeRobberPanelView becomeRobberPanelView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

