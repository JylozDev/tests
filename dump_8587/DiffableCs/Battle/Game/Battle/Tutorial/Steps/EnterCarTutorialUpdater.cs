namespace Game.Battle.Tutorial.Steps;

public class EnterCarTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PlotSlotModel _playerPlotSlotModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private bool _hasFinished; //Field offset: 0x30
	private IPlotCarModel _carModel; //Field offset: 0x38
	private IMarkerModel _hudMarker; //Field offset: 0x40
	private IMapMarkerModel _mapMarker; //Field offset: 0x48
	private int _spotIndex; //Field offset: 0x50
	private Vector3 _position; //Field offset: 0x54

	public EnterCarTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateMarkers(Vector3 position) { }

	private void RemoveMarkers() { }

	private bool TryGetCar(PlotModel playerPlotModel, out IPlotCarModel carModel) { }

	public override void Update() { }

	private void UpdateMarkers() { }

}

