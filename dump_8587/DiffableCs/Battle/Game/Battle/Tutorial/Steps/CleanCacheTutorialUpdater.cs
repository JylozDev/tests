namespace Game.Battle.Tutorial.Steps;

public class CleanCacheTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PlotSlotModel _playerPlotSlotModel; //Field offset: 0x20
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x28
	private readonly SectorDescription _sectorDescription; //Field offset: 0x30
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private bool _hasFinished; //Field offset: 0x40
	private MainBuildingDescription _mainBuilding; //Field offset: 0x48
	private IMarkerModel _hudMarker; //Field offset: 0x50
	private IMapMarkerModel _mapMarker; //Field offset: 0x58

	public CleanCacheTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, ISettlementHelperModel settlementHelperModel, SectorDescription sectorDescription, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateMarkers() { }

	private void RemoveMarkers() { }

	public override void Update() { }

	private void UpdateMarkers() { }

}

