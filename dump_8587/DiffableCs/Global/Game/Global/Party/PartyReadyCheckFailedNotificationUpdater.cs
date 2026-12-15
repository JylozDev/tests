namespace Game.Global.Party;

public class PartyReadyCheckFailedNotificationUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly LocalizedString _memberNotReady; //Field offset: 0x20
	private readonly HashSet<Int64> _notifiedMembers; //Field offset: 0x28
	private readonly Dictionary<Int64, String> _unansweredMembers; //Field offset: 0x30
	private bool _wasReadyCheck; //Field offset: 0x38
	private bool _wasPlayerReady; //Field offset: 0x39

	public PartyReadyCheckFailedNotificationUpdater(GlobalModel globalModel, PartyLocalization partyLocalization) { }

	private bool IsReadyCheckTimedOut() { }

	private void NotifyUnansweredMembers() { }

	private void TrackMembers() { }

	private void TryNotify(long publicId, string nickname) { }

	public override void Update() { }

}

