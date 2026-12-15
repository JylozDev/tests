namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockDialogModelUpdater : IUpdater
{
	private readonly TattooUnlockDialogModel _dialogModel; //Field offset: 0x10
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x18
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x20
	private TattooUnlockDialogState _lastState; //Field offset: 0x28
	private int _lastPredictionRevision; //Field offset: 0x2C

	public TattooUnlockDialogModelUpdater(TattooUnlockDialogModel dialogModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, SkinCenterModel skinCenterModel) { }

	private void SyncPredictionsWithModel() { }

	public override void Update() { }

	private void UpdateAward() { }

}

