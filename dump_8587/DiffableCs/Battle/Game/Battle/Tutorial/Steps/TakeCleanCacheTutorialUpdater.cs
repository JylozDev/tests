namespace Game.Battle.Tutorial.Steps;

public class TakeCleanCacheTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PlotSlotModel _playerPlotSlotModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private bool _hasFinished; //Field offset: 0x30
	private MainBuildingDescription _mainBuilding; //Field offset: 0x38
	private IMarkerModel _hudMarker; //Field offset: 0x40
	private IMapMarkerModel _mapMarker; //Field offset: 0x48
	private Nullable<Int32> _coins; //Field offset: 0x50

	public TakeCleanCacheTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateMarkers() { }

	private void DisableStep() { }

	private void EnableStep() { }

	private bool IsTakeClearCache(PlayerEntityModel player) { }

	private void RemoveMarkers() { }

	public override void Update() { }

	private void UpdateMarkers() { }

}

