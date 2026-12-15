namespace Game.Battle.Prison.Tattoo.Master;

public class TattooUnlockMarker3DUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly Markers3DModel _markersModel; //Field offset: 0x18
	private readonly Marker3DIconModel _markerModel; //Field offset: 0x20
	private readonly ReputationNewAwardModel _reputationNewAwardModel; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public TattooUnlockMarker3DUpdater(TutorialModel tutorialModel, BattleModel battleModel, ReputationNewAwardModel reputationNewAwardModel, TattooMasterView view, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

