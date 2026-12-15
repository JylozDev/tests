namespace Game;

public class BuiltInUpdater : IUpdater
{
	private readonly BuiltInModel _model; //Field offset: 0x10
	private readonly InputHandlersUpdater _inputHandlersUpdater; //Field offset: 0x18
	private readonly MaintenanceScreenUpdater _maintenanceScreenUpdater; //Field offset: 0x20
	private readonly IUpdater _stopSoundUpdater; //Field offset: 0x28
	private readonly IUpdater _gameAnalyticsSendUpdater; //Field offset: 0x30
	private readonly IUpdater _networkAnalyticsSendUpdater; //Field offset: 0x38
	private bool _isApplicationFocused; //Field offset: 0x40
	private CursorLockMode _lastCursorLockMode; //Field offset: 0x44

	public BuiltInUpdater(BuiltInModel model, ViewContainer viewContainer) { }

	public override void Update() { }

	private void UpdateApplicationFocused() { }

	private void UpdateApplicationQuit() { }

	private void UpdateCursorLockMode() { }

}

