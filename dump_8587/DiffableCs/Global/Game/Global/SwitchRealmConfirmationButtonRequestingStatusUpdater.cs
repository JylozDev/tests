namespace Game.Global;

public class SwitchRealmConfirmationButtonRequestingStatusUpdater : IUpdater
{
	private const int _loading = 0; //Field offset: 0x0
	private const int _icon = 1; //Field offset: 0x0
	private readonly StateElementBase _state; //Field offset: 0x10
	private readonly SwitchRealmDialogModel _dialog; //Field offset: 0x18

	public SwitchRealmConfirmationButtonRequestingStatusUpdater(StateElementBase state, SwitchRealmDialogModel dialog) { }

	public override void Update() { }

}

