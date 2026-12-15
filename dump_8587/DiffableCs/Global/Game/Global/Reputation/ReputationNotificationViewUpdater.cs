namespace Game.Global.Reputation;

public class ReputationNotificationViewUpdater : IUpdater
{
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x10
	private readonly PersonalNotificationView _view; //Field offset: 0x18
	private string _shownText; //Field offset: 0x20

	public ReputationNotificationViewUpdater(ReputationViewModel reputationViewModel, PersonalNotificationView view) { }

	public override void Update() { }

}

