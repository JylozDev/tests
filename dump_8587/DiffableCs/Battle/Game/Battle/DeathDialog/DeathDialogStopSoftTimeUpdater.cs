namespace Game.Battle.DeathDialog;

public class DeathDialogStopSoftTimeUpdater : IUpdater
{
	private readonly DeathScreenModel _model; //Field offset: 0x10
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x18
	private readonly ISetNow _now; //Field offset: 0x20
	private long _lastTs; //Field offset: 0x28

	public DeathDialogStopSoftTimeUpdater(DeathScreenModel model, ModalDialogModel modalDialogModel, ISetNow now) { }

	private void StopSoftTime() { }

	public override void Update() { }

}

