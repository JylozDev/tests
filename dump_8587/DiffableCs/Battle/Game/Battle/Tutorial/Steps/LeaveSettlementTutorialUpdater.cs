namespace Game.Battle.Tutorial.Steps;

public class LeaveSettlementTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private bool _isInProcess; //Field offset: 0x30
	private IMarkerModel _hudMarker; //Field offset: 0x38
	private IMapMarkerModel _mapMarker; //Field offset: 0x40
	private bool _hasMarkers; //Field offset: 0x48

	public LeaveSettlementTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreateMarkers(Vector3 position) { }

	private void RemoveMarkers() { }

	private void StartStep(PlayerEntityModel player) { }

	public override void Update() { }

}

