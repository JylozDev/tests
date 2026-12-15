namespace Game.Screens;

public class MaintenanceScreenUpdater : IUpdater
{
	private readonly MaintenanceScreenModel _maintenanceScreenModel; //Field offset: 0x10
	private readonly EndGameModel _endGameModel; //Field offset: 0x18
	private readonly CursorLockModel _cursorLockModel; //Field offset: 0x20
	private readonly MaintenanceScreenView _maintenanceScreenView; //Field offset: 0x28
	private readonly InputAction _submit; //Field offset: 0x30

	public MaintenanceScreenUpdater(MaintenanceScreenModel maintenanceScreenModel, EndGameModel endGameModel, CursorLockModel cursorLockModel, MaintenanceScreenView maintenanceScreenView, InputAction submit) { }

	private void QuitApplication() { }

	public override void Update() { }

}

