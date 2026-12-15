namespace Game.Battle.Entities.Plot.Builder;

public class PlotPresentationCameraUpdater : IUpdater
{
	private readonly PopUpPresentationDialogModel _dialogModel; //Field offset: 0x10
	private readonly int _entityId; //Field offset: 0x18
	private readonly IDisposable _switchPresentedObjectLayer; //Field offset: 0x20
	private readonly GameObject _presentationCamera; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public PlotPresentationCameraUpdater(PopUpPresentationDialogModel dialogModel, int entityId, CinemachineVirtualCamera presentationCamera, IDisposable switchPresentedObjectLayer = null) { }

	public override void Update() { }

}

