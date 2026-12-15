namespace Game.Global.Reputation;

public class ReputationViewUpdater : IUpdater
{
	private readonly ReputationDialogView _view; //Field offset: 0x10
	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x18
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x20
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x28
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x30
	private ImprisonmentAwardItemDescription _awardItemDescription; //Field offset: 0x38
	private bool _isOwnerAwardItem; //Field offset: 0x40

	public ReputationViewUpdater(ReputationDialogView view, ReputationDialogModel dialogModel, ReputationViewModel reputationViewModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, SkinCenterModel skinCenterModel) { }

	public override void Update() { }

}

