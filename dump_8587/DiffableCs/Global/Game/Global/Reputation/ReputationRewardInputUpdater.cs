namespace Game.Global.Reputation;

public class ReputationRewardInputUpdater : IUpdater
{
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x18

	public ReputationRewardInputUpdater(ReputationViewModel reputationViewModel, GlobalUISoundModel soundModel) { }

	public override void Update() { }

}

