namespace Game.Battle.Tutorial;

public class PlotTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private PlotSlotModel _playerPlotSlotModel; //Field offset: 0x28
	private int _spotIndex; //Field offset: 0x30
	private IUpdater _updater; //Field offset: 0x38
	private IRegisterDisposable _plotRegisterDisposable; //Field offset: 0x40

	public PlotTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateUpdater() { }

	private void Dispose() { }

	private bool HasPlotChanged(PlayerEntityModel player) { }

	private void ReinitializePlayerPlot(PlayerEntityModel player) { }

	public override void Update() { }

}

