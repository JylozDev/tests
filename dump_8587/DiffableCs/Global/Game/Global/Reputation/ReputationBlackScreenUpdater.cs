namespace Game.Global.Reputation;

public class ReputationBlackScreenUpdater : IUpdater
{
	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x10
	private readonly ReputationDialogView _view; //Field offset: 0x18

	public ReputationBlackScreenUpdater(ReputationDialogModel dialogModel, ReputationDialogView view) { }

	public override void Update() { }

}

