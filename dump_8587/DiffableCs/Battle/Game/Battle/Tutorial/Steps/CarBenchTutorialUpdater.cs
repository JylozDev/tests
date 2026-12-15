namespace Game.Battle.Tutorial.Steps;

public class CarBenchTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PlotSlotModel _playerPlotSlotModel; //Field offset: 0x20
	private readonly PlotMainBuildingViewDescriptions _plotMainBuildingViewDescriptions; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private bool _hasFinished; //Field offset: 0x38
	private MainBuildingDescription _mainBuilding; //Field offset: 0x40
	private IMarkerModel _hudMarker; //Field offset: 0x48
	private IMapMarkerModel _mapMarker; //Field offset: 0x50
	private int _spotIndex; //Field offset: 0x58
	private Vector3 _position; //Field offset: 0x5C

	public CarBenchTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, PlotMainBuildingViewDescriptions plotMainBuildingViewDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateMarkers(Vector3 position) { }

	private bool HasVehicle(PlotModel playerPlotModel) { }

	private void RemoveMarkers() { }

	public override void Update() { }

	private void UpdateMarkers() { }

}

