namespace Game.Global.Reputation;

public class ReputationFinalRewardViewUpdater : IUpdater
{
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x10
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x18
	private readonly ReputationDialogView _view; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private ImprisonmentAwardItemDescription _finalDescription; //Field offset: 0x30
	private bool _isButtonVisible; //Field offset: 0x38

	public ReputationFinalRewardViewUpdater(ReputationViewModel reputationViewModel, ReputationSceneModel reputationSceneModel, ReputationDialogView view, GlobalScreenContent globalScreenContent) { }

	private void ResetButtonSelection() { }

	public override void Update() { }

}

