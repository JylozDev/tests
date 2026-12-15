namespace Game.Global.Reputation;

public class ReputationCloseUpdater : IUpdater
{
	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x20
	private bool _isTattooUnlockDialogOpened; //Field offset: 0x28

	public ReputationCloseUpdater(ReputationDialogModel dialogModel, GlobalModel globalModel, ReputationViewModel reputationViewModel) { }

	public override void Update() { }

}

