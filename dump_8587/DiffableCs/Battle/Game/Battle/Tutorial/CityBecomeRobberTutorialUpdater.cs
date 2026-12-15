namespace Game.Battle.Tutorial;

public class CityBecomeRobberTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BecomeRobberPanelView _becomeRobberPanelView; //Field offset: 0x20

	public CityBecomeRobberTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BecomeRobberPanelView becomeRobberPanelView, IRegisterDisposable registerDisposable) { }

	private void DisablePointerView() { }

	private void EnablePointerView() { }

	public override void Update() { }

}

