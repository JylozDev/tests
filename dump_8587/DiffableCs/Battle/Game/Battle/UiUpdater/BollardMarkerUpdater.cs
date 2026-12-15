namespace Game.Battle.UiUpdater;

public class BollardMarkerUpdater : IUpdater
{
	private readonly BollardActiveModel _bollardActiveModel; //Field offset: 0x10
	private readonly MarkersModel _markersModel; //Field offset: 0x18
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x20
	private LocationBollardDescription _locationBollardDescription; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30
	private IMarkerModel _model; //Field offset: 0x38
	private KinematicObjectMovementStateDescription _state; //Field offset: 0x40

	public BollardMarkerUpdater(BollardActiveModel bollardActiveModel, MarkersModel markersModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel) { }

	private void Dispose() { }

	public override void Update() { }

}

