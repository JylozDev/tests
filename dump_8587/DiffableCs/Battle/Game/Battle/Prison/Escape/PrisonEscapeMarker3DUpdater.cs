namespace Game.Battle.Prison.Escape;

public class PrisonEscapeMarker3DUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly Markers3DModel _markersModel; //Field offset: 0x18
	private readonly Marker3DIconModel _markerModel; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public PrisonEscapeMarker3DUpdater(TutorialModel tutorialModel, BattleModel battleModel, PrisonEscapeView view, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

